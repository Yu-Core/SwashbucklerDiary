using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using SwashbucklerDiary.Rcl.Essentials;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Shared;
using System.Text.RegularExpressions;

namespace SwashbucklerDiary.Rcl.Services
{
    public abstract class MediaResourceManager : IMediaResourceManager
    {
        protected readonly IPlatformIntegration _platformIntegration;
        protected readonly IAppFileSystem _appFileSystem;
        protected readonly II18nService _i18n;
        protected readonly ISettingService _settingService;
        protected readonly ILogger _logger;

        protected static readonly MediaResource[] _mediaResources =
        [
            MediaResource.Image,
            MediaResource.Audio,
            MediaResource.Video,
        ];

        protected Dictionary<string, string> routeFilePathMap;

        public MediaResourceManager(IPlatformIntegration mauiPlatformService,
            IAppFileSystem appFileSystem,
            II18nService i18nService,
            ISettingService settingService,
            ILogger<MediaResourceManager> logger)
        {
            _platformIntegration = mauiPlatformService;
            _appFileSystem = appFileSystem;
            _i18n = i18nService;
            _settingService = settingService;
            _logger = logger;

            AssetsDirectoryPath = Path.Combine(_appFileSystem.AppDataDirectory, "Assets");
            if (!Directory.Exists(AssetsDirectoryPath))
            {
                Directory.CreateDirectory(AssetsDirectoryPath);
            }

            foreach (var item in _mediaResources)
            {
                MediaResourceDirectoryPaths[item] = Path.Combine(AssetsDirectoryPath, item.ToString());
            }

            routeFilePathMap = new()
            {
                { $"/{AppFileSystem.AppDataVirtualDirectoryName}", AssetsDirectoryPath },
                { $"/{AppFileSystem.CacheVirtualDirectoryName}", appFileSystem.CacheDirectory },
            };
        }

        protected static readonly string customPathPrefix = $"{AppFileSystem.AppDataVirtualDirectoryName}/";

        public Dictionary<MediaResource, string> MediaResourceDirectoryPaths { get; } = [];
        public string AssetsDirectoryPath { get; }

        public virtual string? MarkdownLinkBase => "";

        public async Task<ResourceModel?> AddAudioAsync()
        {
            string? filePath = await _platformIntegration.PickAudioAsync().ConfigureAwait(false);
            return await AddMediaFileAsync(filePath).ConfigureAwait(false);
        }

        public async Task<ResourceModel?> AddImageAsync()
        {
            string? filePath = await _platformIntegration.PickPhotoAsync().ConfigureAwait(false);
            return await AddMediaFileAsync(filePath).ConfigureAwait(false);
        }

        public async Task<ResourceModel?> AddVideoAsync()
        {
            string? filePath = await _platformIntegration.PickVideoAsync().ConfigureAwait(false);
            return await AddMediaFileAsync(filePath).ConfigureAwait(false);
        }

        public async Task<string?> CreateMediaResourceFileAsync(string targetDirectoryPath, string? sourceFilePath, bool? useOriginalFileName = null)
        {
            if (string.IsNullOrEmpty(sourceFilePath))
            {
                return null;
            }

            useOriginalFileName ??= _settingService.Get(it => it.OriginalFileName);

            string targetFilePath;
            if (useOriginalFileName.GetValueOrDefault() == true)
            {
                var fn = Path.GetFileName(sourceFilePath);
                string folderName = Guid.NewGuid().ToString("N");
                targetFilePath = Path.Combine(targetDirectoryPath, folderName, fn);
            }
            else
            {
                await using var stream = new FileStream(sourceFilePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                        bufferSize: 1024 * 1024, useAsync: true);
                string sha256 = await stream.CreateSHA256Async().ConfigureAwait(false);
                var fn = sha256 + Path.GetExtension(sourceFilePath);
                targetFilePath = Path.Combine(targetDirectoryPath, fn);
            }

            if (useOriginalFileName.GetValueOrDefault() == true || !File.Exists(targetFilePath))
            {
                if (sourceFilePath.StartsWith(_appFileSystem.CacheDirectory))
                {
                    await Task.Run(() => _appFileSystem.FileMove(sourceFilePath, targetFilePath)).ConfigureAwait(false);
                }
                else
                {
                    await _appFileSystem.CopyFileAsync(sourceFilePath, targetFilePath).ConfigureAwait(false);
                }

                await _appFileSystem.SyncFS().ConfigureAwait(false);
            }

            return FilePathToLocalResourceLink(targetFilePath);
        }

        public List<ResourceModel> GetDiaryResources(string? content)
        {
            if (string.IsNullOrEmpty(content))
            {
                return [];
            }

            var resourceUris = new HashSet<string>();
            var resources = new List<ResourceModel>();
            string pattern = @$"(?<=\(|"")({customPathPrefix}.+?\.\S+?)(?=\)|"")";

            foreach (Match match in Regex.Matches(content, pattern))
            {
                string path = GetPathOnly(match.Value).TrimStart('/');
                if (path == string.Empty)
                {
                    continue;
                }

                if (resourceUris.Add(path))
                {
                    resources.Add(new()
                    {
                        ResourceType = GetResourceKind(path),
                        ResourceUri = path,
                    });
                }
            }

            return resources;
        }

        public MediaResource GetResourceKind(string uri)
        {
            var mime = StaticContentProvider.GetResponseContentTypeOrDefault(uri);
            var type = mime.Split('/')[0];

            return type switch
            {
                "image" => MediaResource.Image,
                "audio" => MediaResource.Audio,
                "video" => MediaResource.Video,
                _ => MediaResource.Unknown
            };
        }

        public async Task<AudioFileInfo> GetAudioFileInfo(string uri)
        {
            string? filePath = LocalResourceLinkToFilePath(uri);
            if (!File.Exists(filePath))
            {
                return new();
            }

            try
            {
                var audioFile = TagLib.File.Create(filePath);
                string? pictureUri = null;
                if (audioFile.Tag.Pictures.Length > 0)
                {
                    string fileName = Path.GetFileName(filePath);
                    var picture = audioFile.Tag.Pictures[0];
                    string extension = StaticContentProvider.GetResponseExtensionOrDefault(picture.MimeType);
                    string pictureFileName = $"{fileName}{extension}";
                    pictureUri = await GetAudioFilePicturePath(pictureFileName, picture.Data.Data).ConfigureAwait(false);
                }

                return new()
                {
                    Title = audioFile.Tag.Title,
                    Artists = audioFile.Tag.Performers,
                    Album = audioFile.Tag.Album,
                    Duration = audioFile.Properties.Duration,
                    PictureUri = pictureUri
                };
            }
            catch (Exception e)
            {
                _logger.LogError(e, "TagLib create file fail");
                return new();
            }
        }

        public abstract Task<string?> ToFilePathAsync(MediaResourcePath? mediaResourcePath);

        public async Task<IEnumerable<ResourceModel>?> AddMediaFilesAsync(IEnumerable<string?>? filePaths)
        {
            if (filePaths is null)
            {
                return null;
            }

            List<ResourceModel> resources = [];
            foreach (var filePath in filePaths)
            {
                var resource = await AddMediaFileAsync(filePath).ConfigureAwait(false);

                if (resource is null)
                {
                    continue;
                }

                resources.Add(resource);
            }

            return resources;
        }

        // 将真实的文件路径转化为本地资源链接
        public string FilePathToLocalResourceLink(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return string.Empty;
            }

            // 查找匹配的最长路径前缀
            var match = routeFilePathMap
                .Where(pair => filePath.StartsWith(pair.Value, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(pair => pair.Value.Length)
                .FirstOrDefault();

            if (match.Equals(default(KeyValuePair<string, string>)))
            {
                return string.Empty;
            }

            // 获取相对路径部分并转换分隔符
            var relativePath = filePath.Substring(match.Value.Length)
                .TrimStart(Path.DirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '/');

            // 组合URL并确保不以/开头
            return $"{match.Key.TrimStart('/')}/{relativePath}".TrimEnd('/');
        }

        // 将本地资源链接转换为文件路径
        public string LocalResourceLinkToFilePath(string link)
        {
            if (string.IsNullOrEmpty(link))
            {
                return string.Empty;
            }

            // 标准化链接输入
            var normalizedLink = link.Trim('/');

            // 查找匹配的最长路由前缀
            var match = routeFilePathMap
                .Where(pair => normalizedLink.StartsWith($"{pair.Key.TrimStart('/')}/", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(pair => pair.Key.Length)
                .FirstOrDefault();

            if (match.Equals(default(KeyValuePair<string, string>)))
            {
                return string.Empty;
            }

            // 获取链接剩余部分并转换分隔符
            var remainingPath = normalizedLink.Substring(match.Key.Length)
                .TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar);

            // 组合文件路径
            return Path.Combine(match.Value, remainingPath);
        }

        public async Task<IEnumerable<ResourceModel>?> AddMultipleImageAsync()
        {
            var filePaths = await _platformIntegration.PickMultiplePhotoAsync().ConfigureAwait(false);
            return await AddMediaFilesAsync(filePaths).ConfigureAwait(false);
        }

        public async Task<IEnumerable<ResourceModel>?> AddMultipleAudioAsync()
        {
            var filePaths = await _platformIntegration.PickMultipleAudioAsync().ConfigureAwait(false);
            return await AddMediaFilesAsync(filePaths).ConfigureAwait(false);
        }

        public async Task<IEnumerable<ResourceModel>?> AddMultipleVideoAsync()
        {
            var filePaths = await _platformIntegration.PickMultipleVideoAsync().ConfigureAwait(false);
            return await AddMediaFilesAsync(filePaths).ConfigureAwait(false);
        }

        public async Task<string?> CreateMediaFilesInsertContentAsync(List<string?> filePaths)
        {
            var resources = await AddMediaFilesAsync(filePaths).ConfigureAwait(false);
            return CreateMediaFilesInsertContent(resources);
        }

        public string? CreateMediaFilesInsertContent(IEnumerable<ResourceModel>? resources)
        {
            if (resources is null) return null;
            var insertContents = resources.Select(it => CreateMediaFileInsertContent(it.ResourceUri!, it.ResourceType));
            if (insertContents is null || !insertContents.Any()) return null;
            return $"{string.Join("\n", insertContents)}\n\n";
        }

        public virtual string? ReplaceDisplayedUrlToRelativeUrl(string? content) => content;

        public MediaResourcePath? ToMediaResourcePath(NavigationManager navigationManager, string? url)
        {
            url = ReplaceDisplayedUrlToRelativeUrl(url);

            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            var absoluteUri = navigationManager.ToAbsoluteUri(url).ToString();
            string? relativePath;

            try
            {
                relativePath = navigationManager.ToBaseRelativePath(absoluteUri);
            }
            catch (ArgumentException) // 捕获特定异常
            {
                relativePath = null; // 或设置降级值，如 url（原始URL）
            }

            return new MediaResourcePath
            {
                Url = absoluteUri,
                RelativePathOfBaseUri = relativePath,
                DisPlayedUrl = string.IsNullOrEmpty(relativePath) ? absoluteUri : RelativeUrlToDisplayedUrl(relativePath)
            };
        }

        protected static string? CreateMediaFileInsertContent(string src, MediaResource mediaResource)
        {
            return mediaResource switch
            {
                MediaResource.Image => $"![]({src})",
                MediaResource.Audio => $"<audio src=\"{src}\" controls ></audio>",
                MediaResource.Video => $"<video src=\"{src}\" controls ></video>",
                _ => null
            };
        }

        protected Task<string?> CreateMediaResourceFileAsync(MediaResource mediaResource, string? sourceFilePath)
        {
            var targetDirectoryPath = MediaResourceDirectoryPaths[mediaResource];
            return CreateMediaResourceFileAsync(targetDirectoryPath, sourceFilePath);
        }

        protected async Task<string?> GetAudioFilePicturePath(string fileName, byte[] data)
        {
            string dir = Path.Combine(_appFileSystem.CacheDirectory, "AlbumCover");
            Directory.CreateDirectory(dir);

            string filePath = Path.Combine(dir, fileName);
            if (!File.Exists(filePath))
            {
                await File.WriteAllBytesAsync(filePath, data).ConfigureAwait(false);
                await _appFileSystem.SyncFS().ConfigureAwait(false);
            }

            var relativePath = FilePathToLocalResourceLink(filePath);
            return relativePath;
        }

        protected virtual string? RelativeUrlToDisplayedUrl(string? content) => content;

        static string GetPathOnly(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return string.Empty;

            int dot = url.IndexOf('.');
            if (dot < 0) return string.Empty;

            int cut = url.IndexOfAny(['#', '?'], dot + 1);
            return cut < 0 ? url : url[..cut];
        }

        private async Task<ResourceModel?> AddMediaFileAsync(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return null;
            }

            var kind = GetResourceKind(filePath);
            if (kind == MediaResource.Unknown)
            {
                return null;
            }

            string? uri = await CreateMediaResourceFileAsync(kind, filePath).ConfigureAwait(false);
            if (string.IsNullOrEmpty(uri))
            {
                return null;
            }

            return new()
            {
                ResourceUri = uri,
                ResourceType = kind
            };
        }
    }
}

