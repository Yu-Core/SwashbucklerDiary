using Masa.Blazor;
using SwashbucklerDiary.Rcl.Essentials;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Text.Json;

namespace SwashbucklerDiary.Rcl.Services
{
    public abstract class SettingService : ISettingService
    {
        protected static readonly ConcurrentDictionary<string, object> _defalutSettings = new(new Setting()
                .ToParameters()
                .Where(kv => kv.Value != null)
                .ToDictionary(kv => kv.Key, kv => kv.Value!));

        protected static readonly ConcurrentDictionary<string, object> _defalutTempSettings = new(new Setting()
                .ToParameters()
                .Where(kv => kv.Value != null)
                .ToDictionary(kv => kv.Key, kv => kv.Value!));

        protected IPreferences _preferences;
        protected ConcurrentDictionary<string, object> _tempSettings = [];

        public SettingService(IPreferences preferences)
        {
            _preferences = preferences;
        }

        public event Action? SettingsChanged;

        public virtual Task<bool> ContainsKey(string key)
            => _preferences.ContainsKey(key);

        public virtual Task<T> GetAsync<T>(string key, T defaultValue)
            => _preferences.GetAsync<T>(key, defaultValue);

        public virtual Task SetAsync<T>(string key, T value)
            => _preferences.SetAsync<T>(key, value);

        public virtual Task RemoveAsync(string key)
            => _preferences.RemoveAsync(key);

        public virtual Task RemoveAsync(IEnumerable<string> keys)
            => _preferences.RemoveAsync(keys);

        public virtual Task ClearAsync()
            => _preferences.ClearAsync();

        public T Get<T>(Expression<Func<Setting, T>> expr)
        {
            if (expr.Body is MemberExpression memberExpr)
            {
                return Get<T>(memberExpr.Member.Name);
            }

            throw new ArgumentException("Expression does not contain a member access.");
        }

        public T Get<T>(Expression<Func<Setting, T>> expr, T defaultValue)
        {
            var key = GetSettingKey(expr);
            return Get(key, defaultValue);
        }

        public T Get<T>(string key)
        {
            if (_defalutSettings.TryGetValue(key, out var defaultValue))
            {
                return Get(key, (T)defaultValue);
            }

            return default!;
        }

        public abstract T Get<T>(string key, T defaultValue);

        public Task RemoveAsync<T>(Expression<Func<Setting, T>> expr)
        {
            var key = GetSettingKey(expr);
            return RemoveAsync(key);
        }

        public Task SetAsync<T>(Expression<Func<Setting, T>> expr, T value)
        {
            var key = GetSettingKey(expr);
            return SetAsync(key, value);
        }

        public async Task<Dictionary<string, object?>> SaveSettingsToDictionaryAsync(Func<string, bool>? func = null)
        {
            var defaultSettings = new Setting();
            var properties = defaultSettings.GetType().GetProperties();
            var settings = new Dictionary<string, object?>();

            var getMethod = this.GetType()?.GetMethod(nameof(Get), [typeof(string)])
                         ?? throw new InvalidOperationException($"{nameof(Get)} does not exist");

            if (func is not null)
            {
                properties = properties.Where(it => func.Invoke(it.Name)).ToArray();
            }

            foreach (var property in properties)
            {
                if (property.CanWrite || await ContainsKey(property.Name).ConfigureAwait(false))
                {
                    var getGenericMethod = getMethod.MakeGenericMethod(property.PropertyType);
                    var value = getGenericMethod.Invoke(this, [property.Name]);
                    if (!Object.Equals(value, property.GetValue(defaultSettings)))
                    {
                        settings[property.Name] = value;
                    }
                }
            }

            return settings;
        }

        public async Task SetSettingsFromDictionaryAsync(Dictionary<string, JsonElement> settings, Func<string, bool>? func = null)
        {
            var properties = typeof(Setting).GetProperties().ToDictionary(property => property.Name);
            // GetMethod(nameof(SetAsync)) alone is ambiguous (SetAsync<T>(string, T) and SetAsync<T>(Expression, T)) and throws AmbiguousMatchException.
            var setAsyncMethod = this.GetType()?.GetMethod(nameof(SetAsync), 1, [typeof(string), Type.MakeGenericMethodParameter(0)])
                         ?? throw new InvalidOperationException($"{nameof(SetAsync)} does not exist");
            var getMethod = this.GetType()?.GetMethod(nameof(Get), [typeof(string)])
                         ?? throw new InvalidOperationException($"{nameof(Get)} does not exist");

            var removeKeys = new List<string>();
            foreach (var (key, jsonValue) in settings)
            {
                if (!properties.TryGetValue(key, out var property) || !property.CanRead || (func is not null && !func.Invoke(key)))
                {
                    continue;
                }

                var value = jsonValue.Deserialize(property.PropertyType);
                var getGenericMethod = getMethod.MakeGenericMethod(property.PropertyType);
                var currentValue = getGenericMethod.Invoke(this, [key]);

                if (Object.Equals(value, currentValue))
                {
                    continue;
                }

                if (_defalutSettings.TryGetValue(key, out var defaultValue) && Object.Equals(value, defaultValue))
                {
                    removeKeys.Add(key);
                    continue;
                }

                var setAsyncGenericMethod = setAsyncMethod.MakeGenericMethod(property.PropertyType);
                await (Task)setAsyncGenericMethod.Invoke(this, [key, value])!;
            }

            await RemoveAsync(removeKeys);

            SettingsChanged?.Invoke();
        }

        public T GetTemp<T>(Expression<Func<TempSetting, T>> expr)
        {
            var key = GetTempSettingKey(expr);
            return GetTemp<T>(key);
        }

        public T GetTemp<T>(Expression<Func<TempSetting, T>> expr, T defaultValue)
        {
            var key = GetTempSettingKey(expr);
            return GetTemp<T>(key, defaultValue);
        }

        public T GetTemp<T>(string key)
        {
            if (_tempSettings.TryGetValue(key, out var value))
            {
                return (T)value;
            }

            if (_defalutTempSettings.TryGetValue(key, out var defaulValue))
            {
                return (T)defaulValue;
            }

            return default!;
        }

        public T GetTemp<T>(string key, T defaultValue)
        {
            if (_tempSettings.TryGetValue(key, out var value))
            {
                return (T)value;
            }

            return defaultValue;
        }

        public void RemoveTemp<T>(Expression<Func<TempSetting, T>> expr)
        {
            var key = GetTempSettingKey(expr);
            RemoveTemp(key);
        }

        public void RemoveTemp(string key)
        {
            _tempSettings.TryRemove(key, out _);
        }

        public void SetTemp<T>(string key, T value)
        {
            if (value is not null)
            {
                _tempSettings[key] = value;
            }
        }

        public void SetTemp<T>(Expression<Func<TempSetting, T>> expr, T value)
        {
            var key = GetTempSettingKey(expr);
            SetTemp<T>(key, value);
        }

        private static string GetSettingKey<T>(Expression<Func<Setting, T>> expr) => GetExpressionMemberName(expr);

        private static string GetTempSettingKey<T>(Expression<Func<TempSetting, T>> expr) => GetExpressionMemberName(expr);

        private static string GetExpressionMemberName<T, TResult>(Expression<Func<T, TResult>> expr)
        {
            if (expr.Body is MemberExpression memberExpr)
            {
                return memberExpr.Member.Name;
            }

            throw new ArgumentException("Expression does not contain a member access.");
        }
    }
}
