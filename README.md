#  Space Invaders

Un joc **Space Invaders** dezvoltat în **C#** cu **Windows Forms**, creat ca proiect de liceu. Jucătorul controlează o navă spațială și trebuie să apere Pământul de valurile de extratereștri care coboară progresiv.

---

##  Descriere

Proiectul este o recreere a clasicului joc arcade **Space Invaders** (1978), implementat în C# folosind Windows Forms pentru redarea grafică și gestionarea evenimentelor. Jocul include meniu principal, mai multe ecrane (niveluri / stări), selecție de dificultate și o structură bazată pe multiple formulare Windows.

---

##  Tehnologii

- **Limbaj:** C#
- **Framework:** .NET Framework (Windows Forms)
- **IDE:** Visual Studio 2010
- **Grafică:** GDI+ prin Windows Forms (`PictureBox`, `Timer`, `Graphics`)

---

##  Structura proiectului

| Fișier | Rol |
|---|---|
| `Form1.cs` | Meniul principal – navigare spre joc, opțiuni sau ieșire |
| `Form2.cs` | Ecranul de selecție mod de joc / dificultate |
| `Form3.cs` | Ecran informativ (instrucțiuni / despre joc) |
| `Form4.cs` | Ecranul principal de joc – logica gameplay-ului |
| `Form5.cs` | Ecran intermediar (nivel următor / pauză) |
| `Form6.cs` | Ecran de selecție nivel sau configurare |
| `Form7.cs` | Ecran de Game Over |
| `Form8.cs` | Ecran de victorie / scor final |
| `Program.cs` | Punctul de intrare – lansează `Form1` (meniul principal) |
| `Resources/` | Imagini și resurse grafice (nave, extratereștri, fundaluri) |
| `SPACE INVADERS.sln` | Soluția Visual Studio |

---

##  Cum funcționează

### Meniu principal (`Form1`)
- **Joacă** – pornește jocul (navighează la `Form2` pentru selecție mod)
- **Instrucțiuni** – afișează regulile (`Form3`)
- **Ieșire** – închide aplicația

### Selectare mod / dificultate (`Form2`)
- Alege modul de joc sau dificultatea dorită
- Navighează la ecranul de joc (`Form4`) sau opțiuni suplimentare (`Form6`)

### Joc (`Form4`)
- Nava jucătorului se deplasează **stânga/dreapta** (taste săgeți sau A/D)
- **Bara de spațiu** trage proiectile
- Extratereștrii coboară treptat și trag aleatoriu
- Dacă un extraterestru ajunge la sol sau jucătorul pierde toate viețile → **Game Over** (`Form7`)
- Dacă toți extratereștrii sunt eliminați → **Victorie** (`Form8`)

---

##  Controale

| Tastă | Acțiune |
|---|---|
| `←` / `A` | Mișcare stânga |
| `→` / `D` | Mișcare dreapta |
| `Spațiu` | Tragere proiectil |
| `Esc` | Pauză / Înapoi la meniu |

---

##  Rulare

### Cerințe
- Windows cu .NET Framework instalat
- Visual Studio 2010 sau mai nou

### Pași
1. Deschide `SPACE INVADERS.sln` în Visual Studio.
2. Compilează soluția (`Ctrl+Shift+B`).
3. Apasă `F5` pentru a rula jocul.
4. Alternativ, rulează direct executabilul din folderul `bin/Debug/` sau `bin/Release/`.

---

##  Note

- Proiect realizat în perioada liceului ca exercițiu de programare în C# cu Windows Forms.
- Grafica este bazată pe imagini din folderul `Resources/`.
- Namespace-ul proiectului este `Joc_Nave_Spatiale`.

---

##  Autor

**Bîrsan Ioan-Andrei**  
[github.com/andreiBirsanIoan](https://github.com/andreiBirsanIoan)
