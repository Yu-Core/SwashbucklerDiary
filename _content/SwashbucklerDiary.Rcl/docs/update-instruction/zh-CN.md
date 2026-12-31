# 更新公告

[toc]

## 更新时间

2027.1.1

2027年的第一个版本。原计划2026年最后一天发布的，这样既是第一个也是最后一个。发布耽误了一点时间，没赶上。

今天就是元旦了，祝各位侠客元旦快乐，新的一年，长风万里，快意江湖。

## 前言

感谢 `ค้้้้้้้`,`DF_LCEN`,`新月`,`*白`,`**钧`,`无名侠客`,`徐静芝`,`**昊`,`雅君`,`li`,`**森`,`槟郎`,`joker`,`**杨`,`*梦`,`G*g` 等侠客的捐助和鼓励

项目的发展离不开大家的支持，感兴趣的朋友可以支持一下 [去捐助](sponsor)

最近有好几位开发者提交了pr，在此表示感谢 [self-exiler](https://github.com/self-exiler) , [brokenstring314](https://github.com/brokenstring314) , [qmday](https://github.com/qmday) , [ERROR0cai](https://github.com/ERROR0cai)

## 新增

* 支持阿拉伯语以及RTL布局
* 更新设置 [跳转到相关设置](updateSetting)
* 数字锁支持键盘输入
* 支持引述块 [查看示例](#引述块示例)
* Linux客户端标题栏支持深色模式

## 修复

* 在一些设备上文件夹相关操作失败
* 合并日记后，媒体文件未被记录
* 文件浏览页面音频文件读取异常
* 修复编辑器完全初始化前返回导航时的异常
* 添加媒体文件后，软键盘无法收起
* 桌面端Markdown工具栏悬停提示不显示
* 导入日记时同名标签合并，不再重复创建 [@self-exiler](https://github.com/self-exiler)
* 恢复备份时出现异常 [@brokenstring314](https://github.com/brokenstring314)
* WebDAV 服务器地址不以 / 结尾时请求路径错误，导致配置失败 [@brokenstring314](https://github.com/brokenstring314)
* 以数字开头的标题，大纲无法跳转
* 日记引用标题有时会丢失
* 日记引用和外部链接未包含锚点
* 添加媒体文件偶尔失败
* 首行缩进使图片也被缩进
* 开启使用原始文件名后，包含中文的文件导入异常
* 低版本webview下，手势解锁异常
* 低版本webview下，mermaid图表无法渲染
* 移动端日期选择器和时间选择器，更改前一列后，后面列的值被重置
* Linux客户端点击外部链接后，打开多次浏览器
* Linux客户端任务栏图标和应用名显示异常
* MacOS客户端视频无法全屏播放
* MacOS客户端 UrlScheme 启动参数失效
* 修复 iOS 27 / Mac Catalyst 启动即崩溃 [@qmday](https://github.com/qmday)
* Android客户端经典导航键或小窗时，页面位置偏移
* Windows客户端图片分享，日记中的图片无法显示

## 优化

* 指纹锁不应单独设置
* 取消数字锁并重置时，数字未被清除
* 更改了消息条显示位置
* 优化了日记引用的标题和链接
* 更改一些样式和文本
* 链接卡片仅单独一行时才渲染
* 链接卡片默认不启用
* 桌面端UI布局优化
* 日记卡片加载方式优化
* 图片加载失败样式优化
* 图片分享允许的最大文件大小从10M改为50M [@ERROR0cai](https://github.com/ERROR0cai)
* 备份的设置文件里不再包含默认值
* Android客户端视频的默认封面

## 引述块示例

> [!NOTE]
> Useful information that users should know, even when skimming content.

> [!TIP]
> Helpful advice for doing things better or more easily.

> [!IMPORTANT]
> Key information users need to know to achieve their goal.

> [!WARNING]
> Urgent info that needs immediate user attention to avoid problems.

> [!CAUTION]
> Advises about risks or negative outcomes of certain actions.