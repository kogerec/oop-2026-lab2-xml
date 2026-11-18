# ЛР2 — XML розкладу, Strategy та XSLT

Умова: посібник, стор.22–24. Тематика розкладу дозволена умовою. XML має вкладені Teacher, різну кількість атрибутів Lesson. IXmlSearchStrategy реалізовано класами SaxSearch (послідовний XmlReader, як у навчальному прикладі), DomSearch (XmlDocument), LinqSearch (XDocument). SearchContext делегує пошук обраній стратегії. Пошук комбінує слово та день; день завантажується зі значень атрибутів XML. Clear очищує обидва фільтри та результати. HtmlExporter використовує XslCompiledTransform і обраний XSL-файл, а не конкатенацію HTML.

## Запуск

Потрібні Windows 10 1809+ та .NET 10 SDK з workload `maui-windows` для збирання. Готова автономна версія додається окремо в локальній папці результатів: Програма. Вона не потребує SDK.

```powershell
dotnet workload install maui-windows
dotnet test Tests
dotnet build App -f net10.0-windows10.0.19041.0
dotnet publish App -f net10.0-windows10.0.19041.0 -c Release -r win-x64 --self-contained true -o publish
```

Почніть із файлів samples. UML містить PNG/PDF/drawio. Код Core не залежить від UI.

MAUI переведено на підтримуваний .NET10; план занять містить старі .NET6/7.

## Здача

UML: три PNG або PDF у картку діаграм. Реалізація: посилання на цей репозиторій. Для приватного репозиторію необхідно надати викладачу доступ. Відео необов’язкове.

## Повторна перевірка 18.11.2026

Діаграми перегенеровано та переглянуто; меню й кнопки дублюють основні дії. Основні сценарії готової Windows-програми пройдено через Windows UI Automation, подробиці — у ПЕРЕВІРКА.md.
