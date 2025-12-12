# 编译 PeachPro 4.0(protocol-fuzzer-ce) for windows

## 主要参考

主要参考这位大佬的编译过程，其实主要是安装依赖的过程实在是过于复杂。
<https://medium.com/csg-govtech/lifes-a-peach-fuzzer-how-to-build-and-use-gitlab-s-open-source-protocol-fuzzer-fd78c9caf05e>

## 安装依赖

```bash
# 手动安装 node 14 和 choco
# choco install nodejs-lts --version=14.17.5
choco install python2
choco install ruby --version=2.7.7.1
choco install msys2
choco install mingw
choco install jdk8
choco install xsltproc
choco install git
choco install doxygen.install
choco install visualstudio2017community
```

### 安装顺序

1. 安装 TypeScript Compiler 及 chocolatey
    - <https://nodejs.org/dist/v14.17.1/node-v14.17.1-x64.msi>
    - 安装过程要选择安装 chocolatey 安装后，新开一个管理员模式 powershell 安装 typescript

    ```bash
    npm install typescript@4 --global
    ```

2. 安装 python2.7.18
    - Peach 是基于 python2.7 的，需要安装 python2.7 并增加路径 <https://repo.huaweicloud.com/python/2.7.18/python-2.7.18.amd64.msi>
    - 如果同时安装 python3，可以通过 python launcher 使用 py -2.7 来调用 python2

3. 安装 Ruby 2.7

    - <https://github.com/oneclick/rubyinstaller2/releases/download/RubyInstaller-2.7.3-1/rubyinstaller-2.7.3-1-x64.exe>
    - 安装 msys2 和 mingw development toolchain

4. 使用 choco 安装 Java,xsltprocs,git

    - 使用 choco 安装 Java,xsltprocs,git

5. 安装 doxygen

    - <https://doxygen.nl/files/doxygen-1.9.1-setup.exe>
    - 安装 doxygen 并把 C:\Program Files\doxygen\bin 加到 Path

6. 安装.NET Framework 4.6.1/.NET Framework 4.5.1 及 C++ compilers
    - <https://my.visualstudio.com/Downloads?q=visual%20studio%202017&wt.mc_id=o~msft~vscom~older-downloads>
    - 使用 Visual Studio Community 2017 (version 15.9) 进行安装，安装时间较长。选择：
        - 使用 C++ 的桌面开发
        - 使用 C++ 的 Linux 开发
        - Framework 3.5/4.5/4.5.1/4.6.1/4.6.1SDK

        ![image-20210703111228141](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210703111228141.png)

        ![image-20210703111557242](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210703111557242.png)

        ![image-20210703111724703](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210703111724703.png)

7. Intel Pin

    - windows: <https://software.intel.com/sites/landingpage/pintool/downloads/pin-3.19-98425-gd666b2bee-msvc-windows.zip>
    - linux: <https://software.intel.com/sites/landingpage/pintool/downloads/pin-3.19-98425-gd666b2bee-gcc-linux.tar.gz>
    - 解压到 `3rdParty/pin` 目录下，目录改名为 pin-3.19-98425-msvc-windows

8. Visual C++ Redistributable for Visual Studio 2012 Update 4

    - <https://www.microsoft.com/en-us/download/confirmation.aspx?id=30679&6B49FDFB-8E5B-4B07-BC31-15695C5A2143=1>
    - 下载后直接安装

9. WinDBG & Windows Software Development Kit

    - [下载 WinDbg](https://aka.ms/windbg/download) 这个不安装不影响编译。
    - 下载 [ISO](https://go.microsoft.com/fwlink/p/?linkid=2120735)，挂载后安装，选 Debugging Tools for Windows

    ![img](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/debugger-download-sdk.png)

## 准备代码

```bash
git clone https://gitlab.com/gitlab-org/security-products/protocol-fuzzer-ce.git
```

### 修改代码

当前 commit（Merge branch 'pin3.19support' into 'main'）下修改代码不完整，无法编译，需要修改代码。

`build\config\win.py`

`env['EXTERNALS_x64']` STLIB 中的 'pinvm','m-static','c-static', 'os-apis', 'ntdll-64' 删除

```py
   'STLIB': [
    'pin', 'xed',  'pincrt',

   ],
```

`core\BasicBlocks\bblocks.cpp` 增加 STATIC_ASSERT 定义

```cpp
#define STATIC_ASSERT(expr) typedef char __static_assert[expr ? 1 : -1] __attribute__((__unused__));
```

## 编译步骤

### 修改注册表

通过管理员 PowerShell 执行

```powershell
new-itemproperty -path "HKLM:\SOFTWARE\Microsoft\.NETFramework\v4.0.30319" -name "SchUseStrongCrypto" -Value 1 -PropertyType "DWord";
new-itemproperty -path "HKLM:\SOFTWARE\Wow6432Node\Microsoft\.NETFramework\v4.0.30319" -name "SchUseStrongCrypto" -Value 1 -PropertyType "DWord"
```

### 编译配置

使用以下命令进行配置 -v 显示详细信息，如果有依赖不存在会有打印。

```bash
py -2.7 waf configure -v
```

![image-20210704171922979](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704171922979.png)

如果有 utf-8 的报错，可以不用管。

![image-20210704171820022](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704171820022.png)

`waf configure` 其实也在下载依赖组件，通过 paket 调用 nuget 下载组件（paket.dependencies）,会先下载到 `%USERPROFILE%\.nuget\packages` 再将其中一部分复制到 `paket\packages` 下。

这个过程对网络要求较高，网络好一会就下好了，可以使用下面的命令单独下载组件

```bash
\protocol-fuzzer-ce\paket\.paket> .\paket.exe restore --verbose
```

这里提供了下载好的 zip 包 (<https://github.com/sfncat/peach/blob/main/packages.zip>)，可以在执行 configure 之前解压放到 `%USERPROFILE%\.nuget\packages` 目录

![image-20210704172309833](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704172309833.png)

最后会提示成功

![image-20210704191059162](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704191059162.png)

### 编译

如果 configure 正常，build 一般成功率就比较高了。

```bash
py -2.7 waf build
```

![image-20210704173206262](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704173206262.png)

```bash
waf install
```

![image-20210704173528674](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704173528674.png)

可执行文件在 `protocol-fuzzer-ce\output` 下

## 样例测试套

这里根据这位大佬给的样例改造了一个正常一点样例测试套，主要用来测试一下 peach 是否可以正常运行。熟悉的 peach 界面出现了：）

![image-20210704184739047](https://raw.githubusercontent.com/sfncat/peach/refs/heads/main/doc/README.assets/image-20210704184739047.png)

测试套 <https://github.com/sfncat/peach/tree/main/pits/http> 放到 pits/http 目录下
