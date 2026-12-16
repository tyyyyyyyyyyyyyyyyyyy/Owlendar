[README.md](https://github.com/user-attachments/files/36418165/README.md)
# Owlendar · 猫头鹰计划表

一款科研人的中文 Windows 桌面日历。把本周计划排开，记下今天读到哪一页，也让小咕、团子和墨豆来陪你开一场迷你组会。

**[使用指南](Owlendar/docs/guide.md)　·　[更新记录](Owlendar/CHANGELOG.md)　·　[数据与隐私](Owlendar/PRIVACY.md)　·　[联系创作者](#联系创作者)**

![连续滚动日历与伙伴团子，展示示例日程](Owlendar/docs/calendar.png)

## 在 Windows 上使用

1. 打开本项目的 **Releases**，下载最新版本下的 **OwlendarFestival-4.9.1-Windows.zip**。名为 Source code 的文件供开发者使用。
2. 右键选择「全部解压」，将程序放在固定位置，双击 **OwlendarFestival-4.9.1.exe**。需要 .NET Framework 4.8。此版本未做代码签名，请核对下载来源。
3. 按 **Ctrl + N** 写下第一件事，点击日程左侧的色条勾选完成。需要收提醒时可最小化程序，关闭窗口会退出。

从 4.9 升级时先导出备份、退出旧版。同一 Windows 账户会继续使用原来的日程库。用过开机启动的用户，请在「设置 → 快捷键与窗口」检查路径。

## 4.9.1 新玩法

- 计划卡点「好的」收起，点中间延后 10 分钟，点下箭头自选时长。不会更改计划时间或重复发送推送。
- 三只伙伴分别记录漫游进度，每站抽一个动作。右键伙伴查看「漫游」，或到「动作 → 专属 → 漫游发现」试演。

## 可以先试试

| 想做什么 | 从哪里开始 |
| --- | --- |
| 找去年回家的日期 | 按 Ctrl + F 输入「回家」，选「截至今天」，还可加上年份 |
| 接着上次往下读 | 在「本次进度」记下「读到第 55 页」。下次查书名，点「接着安排」 |
| 准备周报 | 在日期加号里的「每日总结」记几句，周末从底栏打开「周报」 |
| 安排轻重缓急 | 打开「四象限」，也可以单击伙伴，用文字草拟计划再确认 |
| 换个看法 | 在日历视图切到连续滚动或三周。设置面板的字号与间距能单独调 |
| 收到小惊喜 | 右键给伙伴换装，双击看动作，五连点让它出门。想安静时可以暂停活动 |

### 今天谁主持组会？

![小咕、团子和墨豆的迷你组会动画](Owlendar/docs/meeting.gif)

在「伙伴串门」选择「三位一起 → 迷你组会」。装扮、节日换装和天气互动都可单独调整。想看更多手势，打开伙伴装扮里的「操作指南」。

<details>
<summary>看看设置与反馈面板</summary>

![带搜索的设置页](Owlendar/docs/settings.png)
![伙伴明信片与反馈邮箱](Owlendar/docs/feedback.png)

</details>

## 本地构建和检查

使用带有 .NET Framework 4.8 的 64 位 Windows，在可写的短路径解压源码。先进入 Owlendar 子文件夹，在包含 build.ps1 的文件夹中打开 PowerShell，检查脚本后运行第一行即可生成正式版。构建使用系统自带的 C# 编译器和 WPF，无需下载 NuGet 依赖。

~~~powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\build.ps1 -Test
.\Check.exe -breeze
.\Check.exe -public
.\Check.exe -echo
.\Check.exe -meadow -still
.\Check.exe -aura-page
.\Check.exe
~~~

程序代码在 Owlendar/src，测试在 Owlendar/tests。测试使用示例数据，需可用的 Windows 图形桌面。上面的六个检查依次覆盖漫游与稍后提醒、发布页面与数据保护、查记录与动画、设置与天气、氛围装扮和基础回归。生成的文件在 checks。另有可选联网检查，运行 .\Check.exe -sky-probe 会向天气服务查询北京。

日历和聊天在本机保存。邮件提醒、微信推送和联网天气可按需开启。天气来自 [Open-Meteo](https://open-meteo.com/)（[CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)），地名来自 [GeoNames](https://www.geonames.org/)。应用把天气代码、风速和温度转成伙伴场景。使用服务前请查看 [Open-Meteo 条款](https://open-meteo.com/en/terms)。

## 联系创作者

遇到问题，想让日历更顺手，或者有一件想给小伙伴穿的衣服？欢迎写给 [yiiii.tan.1@gmail.com](mailto:yiiii.tan.1@gmail.com) 或 [xihaaa@163.com](mailto:xihaaa@163.com)。在日历上按 **F1** 也能找到我们。

请附上版本、操作步骤和预期效果。截图请先打码，不要公开日程库、聊天、邮箱授权码或推送密钥。
