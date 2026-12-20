# 연우야 변환해줘

[Windows 64비트용 실행 파일 다운로드](https://github.com/mixxion777/yeonwoo-hwpx/releases/latest/download/Yeonwoo.exe)

한글 설치 없이 HWPX를 HWP로 변환합니다. 문서는 PC에서 처리합니다.

1. Yeonwoo.exe를 실행합니다. 코드 서명이 없어 Windows에서 경고가 표시될 수 있습니다.
2. HWPX 파일을 선택하거나 창에 끌어 놓습니다.
3. 변환이 끝나면 다운로드 폴더가 열립니다. 같은 이름의 파일이 있으면 번호를 붙여 저장합니다.

복잡한 서식과 수식은 원본과 비교해 주세요.

## 빌드
[rhwp v0.9.2](https://github.com/edwardkim/rhwp/releases/tag/v0.9.2)의 Windows x86_64 ZIP을 r.zip으로 저장합니다. rhwp는 Edward Kim의 MIT 라이선스 프로젝트이며 원본 ZIP의 라이선스 및 고지를 실행 파일에 포함합니다.

Windows PowerShell에서 UTF-8로 저장한 소스를 빌드합니다.

```powershell
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /codepage:65001 /target:winexe /platform:x64 /r:System.IO.Compression.dll /resource:r.zip,engine /out:Yeonwoo.exe Standalone.cs
```
