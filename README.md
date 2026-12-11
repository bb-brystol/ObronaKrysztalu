# Obrona Kryształu

Gra 3D typu tower defense. Obcy lecą po ścieżce do kryształu. Gracz stawia wieże i broni kryształu przez 20 fal na 4 poziomach.

## Autor

Bartłomiej Bryś, nr albumu 163013

## Dane projektu

| Pole | Wartość |
|---|---|
| Wersja Unity | 6000.4.6f1 |
| Wariant | 3D, Built-in |
| Scena | Assets/Scenes/Level_01_Defense.unity |
| Grafika i dźwięki | Kenney, licencja CC0 |

## Jak uruchomić

1. Otwórz projekt w Unity Hub w wersji 6000.4.6f1.
2. Otwórz scenę Assets/Scenes/Level_01_Defense.unity.
3. Kliknij Play.

Opcja menu Obrona Krysztalu > Zbuduj gre tworzy plik Build/ObronaKrysztalu.exe.

## Sterowanie

| Klawisz | Akcja |
|---|---|
| Lewy przycisk myszy | Budowa, wybór wieży, zbiór kryształów |
| 1 2 3 4 | Wybór wieży |
| Z C V | Ulepszenie: szybkość, zasięg, obrażenia |
| Spacja | Następna fala |
| W A S D, Q E, kółko myszy | Ruch, obrót i przybliżenie kamery |
| Esc | Pauza |

## Testy

| Test | Oczekiwany wynik | Wynik |
|---|---|---|
| Uruchomienie gry | Menu działa. Brak błędów. | Zaliczony |
| Wróg w triggerze kryształu | Życie spada raz na wroga. | Zaliczony |
| Budowa i ulepszenie wieży | Złoto spada. Trzecia ścieżka ulepszeń jest zablokowana. | Zaliczony |
| Rozegranie 20 fal | Co 5 fal boss. | Zaliczony |
| Restart poziomu | Scena ładuje się od nowa. 20 żyć, fala 0. | Zaliczony |
| Poziomy 1 do 3 | Wygrana. | Zaliczony |
| Poziom 4 | Bot przegrał w fali 20. Poziom został potem ułatwiony. | Do sprawdzenia |
| Konsola | Brak wyjątków. | Zaliczony |

Zrzuty ekranu są w folderze Docs/Screenshots.

## Znane problemy

1. UI jest zrobione w OnGUI, a nie w Canvas z TextMeshPro.
2. Projekt używa starego Input Managera.
3. Projekt używa wbudowanego pipeline zamiast URP.
4. Mapa, wieże i wrogowie powstają z kodu. Scena w edytorze zawiera tylko grupy.
