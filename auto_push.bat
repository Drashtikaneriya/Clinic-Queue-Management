@echo off
cd /d "c:\Users\Lenovo\OneDrive\Desktop\ClinicCMS\ClinicCMS"
git init
git add .
git commit -m "Auto push at 1 PM"
git branch -M main
git remote add origin https://github.com/Drashtikaneriya/Clinic-Queue-Management.git 2>nul
git remote set-url origin https://github.com/Drashtikaneriya/Clinic-Queue-Management.git
git push -f -u origin main
exit
