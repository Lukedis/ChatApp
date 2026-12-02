# Chat App

基于 **WPF + .NET 8** 的桌面聊天客户端：登录 / 注册、会话列表、消息气泡与图片消息、用户设置页，
界面使用自定义标题栏、明暗两套主题与页面切换动画。

## 截图

| 登录 | 会话 |
| :---: | :---: |
| ![登录](docs/screenshots/01-login.png) | ![会话](docs/screenshots/02-chat.png) |

用户设置页：

![设置](docs/screenshots/03-settings.png)

## 技术栈

C# / .NET 8 (WPF) / MVVM / PropertyChanged.Fody / Font Awesome / 自定义控件与值转换器

## 结构

```
Chat_App/
├─ Pages/            登录、注册、聊天三个页面
├─ Constrols/        会话列表、消息列表、气泡、侧栏菜单、设置面板等自定义控件
├─ ViewModels/       页面 / 会话 / 消息 / 设置视图模型（含设计时数据）
├─ Styles/ Themes/   颜色、字体、按钮样式与明暗主题
├─ Animations/       页面切换与元素动画
├─ Ioc/              简易 IoC 容器、日志与文件服务
└─ AttachedProperties/  焦点、滚动、密码框等附加属性
```

## 运行

```powershell
dotnet build .\Chat_App.sln
dotnet run --project .\Chat_App
```

当前为界面演示版本，登录与消息数据均为本地示例数据，未接入真实服务端。
