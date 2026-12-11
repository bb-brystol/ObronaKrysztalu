# Obrona Kryształu

Gra 3D typu tower defense. Obcy lecą po ścieżce do kryształu. Gracz stawia wieże i broni kryształu przez 20 fal.

## Dane projektu

| Pole | Wartość |
|---|---|
| Wersja Unity | 6000.4.6f1 |
| Wariant | 3D |
| Pipeline | Wbudowany (Built-in) |
| Scena | Assets/Scenes/Level_01_Defense.unity |
| Build | Build/ObronaKrysztalu.exe |
| Grafika i dźwięki | Kenney (licencja CC0) |

## Jak uruchomić

1. Otwórz projekt w Unity Hub. Wybierz wersję 6000.4.6f1.
2. Otwórz scenę Assets/Scenes/Level_01_Defense.unity.
3. Kliknij Play.

Gotowa gra jest w pliku Build/ObronaKrysztalu.exe.

Menu Obrona Krysztalu w edytorze ma dwie opcje.
1. Przygotuj scene. Tworzy tagi, warstwy, materiały, prefaby i scenę.
2. Zbuduj gre. Tworzy plik exe w folderze Build.

## Cel i zasady

1. Gracz ma 20 żyć kryształu.
2. Poziom ma 20 fal. Co 5 fal leci boss. Ostatnia fala jest najtrudniejsza.
3. Wróg, który dotrze do kryształu, zabiera życie.
4. Wygrana to przetrwanie 20 fal. Przegrana to utrata wszystkich żyć.
5. Są 4 poziomy. Kolejny poziom odblokowuje się po wygranej.

## Poziomy

| Poziom | Pora roku | Wygląd |
|---|---|---|
| 1 Wiosenna Łąka | Wiosna | Świeża trawa, kwiaty, płatki w powietrzu, różowa poświata |
| 2 Letnia Dolina | Lato | Złota trawa, niebieskie jezioro z kajakiem, słońce w rogu |
| 3 Jesienny Las | Jesień | Pomarańczowe drzewa, grzyby, dynie, liście, złota poświata |
| 4 Lodowa Twierdza | Zima | Śnieg, zamarznięte jezioro, szron na brzegach ekranu |

Ufo zmieniają kolor co 4 fale. Kolejno: zwykły, żółty, pomarańczowy, czerwony, fioletowy.

## Sterowanie

| Klawisz | Akcja |
|---|---|
| Lewy przycisk myszy | Budowa, wybór wieży, zbiór kryształów |
| Prawy przycisk myszy | Anuluj wybór |
| 1 2 3 4 | Wybór wieży |
| Z C V | Ulepszenie: szybkość, zasięg, obrażenia |
| X lub Delete | Sprzedaż wieży |
| Spacja | Następna fala |
| F | Prędkość gry |
| R | Meteor |
| W A S D | Ruch kamery |
| Q E | Obrót kamery |
| Kółko myszy | Przybliżenie |
| H | Pomoc |
| Esc lub P | Pauza |

## Struktura projektu

| Folder | Zawartość |
|---|---|
| Assets/Scenes | Scena Level_01_Defense |
| Assets/Scripts/Core | Game, GridMap, CameraRig, Palette, Models, ProjectLayers, Weather, LifecycleProbe |
| Assets/Scripts/Gameplay | Tower, Enemy, Projectile, Meteor, CrystalGate, RotateMarker, MoveToPoint |
| Assets/Scripts/Data | GameData, WaveGenerator, SeasonStyle |
| Assets/Scripts/UI | GameUI, MenuBackdrop, SeasonGlow |
| Assets/Prefabs | PF_Tower, PF_Enemy, PF_Projectile, PF_Crystal |
| Assets/Materials | M_Base, M_Line |
| Assets/Art/Resources | Modele i ikony Kenney |
| Assets/Audio/Resources | Dźwięki Kenney |
| Assets/Editor | ProjectSetup, KenneyImport |

## Hierarchia sceny

| Obiekt | Rola |
|---|---|
| Environment | Mapa i ozdoby. Powstają przy starcie poziomu. |
| Gameplay | Wieże, wrogowie, pociski i kryształ. |
| Lighting | Directional Light i Point Light przy krysztale. |
| Main Camera | Kamera z CameraRig. |
| Game | Główny skrypt gry. Ustawienia są w Inspectorze. |
| LifecycleProbe | Sonda cyklu życia skryptu. |

## Tagi i warstwy

| Tag | Obiekt |
|---|---|
| Crystal | Kryształ z triggerem |
| Enemy | Wróg |
| Tower | Wieża |
| Projectile | Pocisk |

| Warstwa | Obiekty |
|---|---|
| Environment | Kafelki mapy i podłoże |
| Gameplay | Wieże, wrogowie, pociski, kryształ |
| Decoration | Drzewa, kamienie i inne ozdoby |

Warstwy Environment i Decoration nie zderzają się z niczym. Ustawia to macierz kolizji.

## Fizyka

1. Kryształ ma SphereCollider z Is Trigger.
2. Wróg ma Rigidbody kinematyczny i SphereCollider.
3. CrystalGate w OnTriggerEnter sprawdza tag Enemy. Potem wróg zabiera życie.
4. Wróg ma też zapas. Gdy dojdzie do końca ścieżki, też zabiera życie. Flaga chroni przed podwójnym liczeniem.

## Ustawienia w Inspectorze

| Skrypt | Pola |
|---|---|
| Game | Referencje do kamery, światła, grup, prefabów i materiałów. Życia, bonus za wczesną falę, wzrost życia wrogów, limit klatek. |
| Tower | Zasięg na poziom, mnożnik obrażeń, mnożnik szybkości, koszt ulepszenia, szybkość obrotu. |
| Enemy | Wysokość lotu, czas leczenia, szybkość obrotu. |
| Projectile | Wysokość łuku. |
| CrystalGate | Promień triggera, model kryształu. |
| CameraRig | Kąt kamery, pole widzenia 60. |
| RotateMarker | Szybkość obrotu, wysokość i tempo kołysania. |
| MoveToPoint | Cel, szybkość, ukrycie po dotarciu. |

## Testy

Testy robi bot w buildzie. Bot stawia wieże, ulepsza je i puszcza fale na przyspieszeniu x5.

| Test | Czynność | Oczekiwany wynik | Wynik |
|---|---|---|---|
| T1 Start | Uruchom grę. | Menu z pikselowym tłem. Brak błędów. | Zaliczony |
| T2 Scena | Sprawdź obiekty sceny. | Kamera, kryształ z tagiem Crystal, warstwa Gameplay, trigger włączony. | Zaliczony |
| T3 Trigger | Wróg dolatuje do kryształu. | Życie spada raz na wroga. | Zaliczony |
| T4 Budowa | Postaw wieżę za złoto. | Złoto spada. Wieża strzela. | Zaliczony |
| T5 Ulepszenia | Ulepsz dwie umiejętności. | Trzecia jest zablokowana. | Zaliczony |
| T6 Fale | Rozegraj 20 fal. | Co 5 fal boss. Kolor ufo zmienia się co 4 fale. | Zaliczony |
| T7 Restart | Kliknij Od nowa. | Scena ładuje się od nowa. Życie 20, fala 0. | Zaliczony |
| T8 Wygrana | Przetrwaj 20 fal. | Panel wygranej i gwiazdki. | Zaliczony |
| T9 Pory roku | Uruchom poziomy 1 do 4. | Wiosna, lato, jesień, zima. Jezioro na 2 i 4. | Zaliczony |
| T10 Konsola | Przejrzyj log. | Brak wyjątków. | Zaliczony |

Wyniki bota:

| Poziom | Wynik | Życie na końcu |
|---|---|---|
| 1 Wiosenna Łąka | Wygrana | 20 |
| 2 Letnia Dolina | Wygrana | 20 |
| 3 Jesienny Las | Wygrana | 10 |
| 4 Lodowa Twierdza | Przegrana w fali 20 | 0 |

Poziom 4 jest najtrudniejszy. Bot gra prosto i przegrał z ostatnim bossem. Po tym teście poziom 4 został ułatwiony. Złoto na start wzrosło z 300 do 380. Siła wrogów spadła z 1,45 do 1,3.

Zrzuty ekranu są w folderze Docs/Screenshots.

## Skrypty z kursu

| Skrypt | Użycie w grze |
|---|---|
| RotateMarker | Obraca i kołysze kryształ. Pola w Inspectorze. |
| MoveToPoint | Zebrany kryształ ze złoża leci do Wielkiego Kryształu. |
| LifecycleProbe | Wypisuje Awake, OnEnable, Start i OnDisable. Liczy kroki FixedUpdate. |
| Enemy | Ruch wroga w FixedUpdate przez Rigidbody.MovePosition. |
| Game | Restart przez SceneManager.LoadScene. |

## Znane problemy i ograniczenia

1. UI jest zrobione w OnGUI. Kurs używa Canvas i TextMeshPro.
2. Projekt używa starego Input Managera. Kurs używa nowego Input System.
3. Projekt używa wbudowanego pipeline. Kurs zakłada URP.
4. Mapa, wieże i wrogowie powstają z kodu przy starcie poziomu. Dlatego scena w edytorze jest pusta poza grupami.
5. Postęp gry zapisuje się w PlayerPrefs.
