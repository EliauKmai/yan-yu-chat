# 言遇——基于 TCP 的在线交友即时通讯平台（WordMeet）

## 简介

「言遇」是一个客户端/服务端（C/S）结构的在线交友演示程序：服务端监听 TCP 端口，客户端登录后可使用聊天大厅（广播）与私聊，界面中展示昵称、性别、年龄、头像与个性签名等信息。

## 技术栈

- **语言与运行时**：C#、**.NET 7**（`net7.0-windows`）
- **界面**：**Windows Forms**、**SunnyUI** 3.6.6
- **网络**：`TcpListener` / `TcpClient`、`BinaryReader` / `BinaryWriter`
- **并发**：多线程、`Task.Run`

## 目录结构

| 目录 | 说明 |
|------|------|
| `server/` | 服务端 WinForms 工程 |
| `client/` | 客户端 WinForms 工程 |
| `wordmeet.sln` | Visual Studio 解决方案 |

默认监听端口：**51888**（见服务端 `CC` 配置）。

## 运行说明

1. 安装 [.NET 7 SDK](https://dotnet.microsoft.com/download/dotnet/7.0)，操作系统需为 **Windows**（项目目标为 `net7.0-windows`）。
2. 使用 Visual Studio 打开 `wordmeet.sln`，或直接执行：
   - `dotnet build wordmeet.sln`
3. **先启动服务端**，再启动一个或多个客户端；客户端需能访问服务端所在主机的 IP 与端口。
4. 头像等资源路径相对于程序启动目录下的 `Photo` 等文件夹，请保证资源文件随可执行程序一同部署。

## 开发与构建工具

推荐使用 **Visual Studio 2022** 打开本解决方案进行调试与打包。
