@echo off
echo [1/3] 正在清理旧发布文件...
if exist "bin\Release\publish" rmdir /s /q "bin\Release\publish"

echo [2/3] 正在发布项目...
dotnet publish --configuration Release --output "bin\Release\publish" --runtime win-x86 --self-contained false /p:PublishSingleFile=false

echo [3/3] 发布完成！
echo 文件已输出至: bin\Release\publish
pause