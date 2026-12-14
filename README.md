# Notes

A small, offline notes app for Android, built with .NET MAUI.

## Features

- Create, edit and delete notes
- Saves automatically as you type
- Search by title or content
- Confirmation before deleting
- Notes are stored on your device as a JSON file

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- MAUI Android workload: `dotnet workload install maui-android`
- Android SDK and a JDK
- A phone or emulator running Android 7.0 (API 24) or later

## Run

With USB debugging enabled and your phone plugged in:

```
dotnet build -t:Run -f net11.0-android -c Release
```

## Build an APK

```
dotnet publish -f net11.0-android -c Release -p:AndroidPackageFormats=apk
```

The signed APK is in `bin/Release/net11.0-android/publish/`.

Debug builds fill an empty list with test notes. Release builds don't.

## License

[CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/)
