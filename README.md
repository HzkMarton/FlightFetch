# FlightFetch

![C#](https://img.shields.io/badge/C%23-Programming%20Language-blue)
![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Cross--Platform%20Framework-512BD4)
![XAML](https://img.shields.io/badge/XAML-UI%20Markup-orange)
![HTTP GET](https://img.shields.io/badge/HTTP%20GET-HttpClient-brightgreen)
![External API](https://img.shields.io/badge/External%20API-REST%20%2F%20JSON-yellow)

A **FlightFetch** egy C# MAUI alapú mobilos alkalmazás, amely a keresett település fölötti repülőket és azok részletes adatait listázza

- **Nyelv:** C#
- **Felhasználói felület:** MAUI / XAML
- **Adatlekérés:** openstreetmap.org, opendata.adsb.fi

## Funkciók

- Település nevének kiválasztása
- Repülők részletes adatainak megtekintése

## Képernyők és felhasználói felület

Az alkalmazás a következő fő képernyőket tartalmazza:

- **Főmenü** — itt lehet kiválasztani a települést
- **Repülők** — táblázatos nézetben itt találhatóak az API-ból lekért repülők
- **Repülő** — a kiválasztott repülő részletes adatait tartalmazó aloldal

## Technológiai stack

> [!NOTE]
> - Windows vagy Android operációs rendszer
> - Visual Studio
> - .NET SDK 9

## Használat

A keresett települést a főoldalon található szövegdobozba kell beírni. Ezt követően nyomja meg a kék "Keresés" gombot, ekkor elindul a repülők lekérése. Az applikáció, ha megtalálta a települést, automatikusan átírányít a repülők oldalra, ellenkező esetben nem történik semmi. A repülők oldalon egy tetszőleges sorra kattintva kiválaszthatjuk a keresett repülőt. Ez átirányít egy új oldalra, ahol részletes paramétereket kapunk. Vissza navigálni Windows-on az ablak tetején lévő nyíllal, Androidon a vissza gombbal lehet.

## Fejlesztés

Hozzájárulás lépései:

1. Forkold a repót.
2. Klónozd a saját forkodat.
3. Hozz létre új branchet.
4. Végezd el a szükséges változtatásokat.
5. Teszteld a módosításokat.
6. Hozz létre pull requestet.

Kódstílus:

- Tiszta és olvasható C# kód.
- Beszédes elnevezések.
- Konzisztens UI-struktúra az XAML fájlokban.

## Licenc

A licencfeltételek részleteiért tekintsd meg a [LICENSE](LICENSE) fájlt.
