# Katalog — zasady projektu

- Interfejs użytkownika wyłącznie po polsku; nazwy plików, klas, pól i metod wyłącznie po angielsku.
- Jeden ekran to dokładnie jeden plik `.axaml` i jeden powiązany plik `.axaml.cs`, bez osobnych klas ViewModel i bez data bindingu.
- Każdy ekran będący `UserControl` musi mieć publiczny konstruktor bezparametrowy (brak ostrzeżeń `AVLN3001`).
- Nie dodawaj do `katalog.csproj` żadnych paczek NuGet ani bibliotek spoza domyślnego szablonu Avalonia.
- Dane wczytuj i dopisuj wyłącznie do pliku `dane/pozycje.txt` w formacie `tytuł;rok;ocena` (jedna pozycja w linii).
- Wszystkie operacje na plikach wykonuj jawnie w kodowaniu UTF-8 bez BOM (`new UTF8Encoding(false)`).
- Nie modyfikuj plików, o których zmianę nie było prośby w bieżącym zadaniu.
- Każda metoda może mieć maksymalnie 20 linii i odpowiadać za jedną czynność.
