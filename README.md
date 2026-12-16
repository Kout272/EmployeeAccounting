# EmployeeAccounting

Тестирующие задание "Учет работников"

## Подготовка и запуск проекта

База данных `employee_accounting` со всеми таблицами, справочниками и тестовыми работниками уже развернута на приложенной виртуальной машине.

1. Импортируйте образ виртуальной машины в VMware, запустите ее и войдите в Ubuntu
    (пользователь `Тимур` / `qwe`, пароль от Ubuntu `1208`).
3. Откройте терминал в Ubuntu и узнайте IP-адрес виртуальной машины командой:
   ```bash
   hostname -I
   ```
4. Склонируйте репозиторий и в папке `src/EmployeeAccounting.WinForms/` скопируйте файл `appsettings.Example.json`, переименовав копию в `appsettings.json`.
5. Откройте `appsettings.json` и вставьте туда IP-адрес виртуальной машины:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=IP_ВИРТУАЛЬНОЙ_МАШИНЫ;Port=5432;Database=employee_accounting;Username=Timur;Password=1208"
     },
     "SeedData": {
       "Directory": "Data"
     }
   }
   ```
6. Откройте `EmployeeAccounting.slnx` в Visual Studio, выберите проект `EmployeeAccounting.WinForms` как запускаемый и запустите приложение.
