using System;
using System.Collections.Generic;

/*
 * Universitetssystem - Obligatorisk oppgave
 *
 * Kort oversikt over oppgaven (hvor i koden kravene er oppfylt):
 * - Del 1 (innlevering): Kildekoden er Program.cs.
 * - Brukere: klasse `Student` og `Ansatt` arver fra `Bruker` (se under).
 *   - Student har `StudentID`, navn, epost, og liste over kurs => implementert i `Student`.
 *   - Utvekslingsstudent: ekstra felt `HjemUniversitet`, `Land`, `Periode` => implementert i `Student`.
 *   - Ansatt har `AnsattID`, navn, epost, `Stilling`, `Avdeling` => implementert i `Ansatt`.
 * - Kurs: oppretting, påmelding, liste og søk => metoder `OpprettKurs`, `MeldStudent`, `PrintKurs`, `SokKurs`.
 * - Bibliotek: registrere bøker, låne og returnere => `RegistrerBok`, `LanBok`, `ReturnerBok`, `SokBok`.
 *
 * Merk: følgande krav mangler eller er delvis implementert:
 * - Lån knyttet til en bruker (må lagre hvem som låner) er ikke implementert i denne versjonen.
 * - Lånehistorikk / aktive lån er ikke implementert og er merket som TODO.
 *
 * Kommentarer i koden forklarer hvor hver funksjon realiseres og hvordan den brukes.
 */

// -------------------------------------------
// BRUKER
// -------------------------------------------
public class Bruker
{
    // Felles egenskaper for alle brukere (Student og Ansatt arver dette)
    public string Navn { get; set; }
    public string Epost { get; set; }

    // Konstruktør. Kalles når et Bruker-objekt opprettes.
    public Bruker(string navn, string epost)
    {
        Navn = navn;
        Epost = epost;
    }
}

// -------------------------------------------
// STUDENT
// -------------------------------------------
// Student arver fra Bruker.
// : betyr arv i C#.
public class Student : Bruker
{
    // Unike felt for student-rollen (oppgave krav)
    public string StudentID { get; set; }

    // Ekstra felt for utvekslingsstudent. (Deloppgave: støtte utvekslingsstudenter)
    // Disse feltene kan være null/empty for vanlige studenter.
    public string HjemUniversitet { get; set; }
    public string Land { get; set; }
    public string Periode { get; set; }

    // Liste over kurs studenten er meldt opp i.
    // Brukes når student meldes på kurs (MeldStudent) og for å vise oversikt.
    public List<Kurs> KursListe { get; set; }

    // Konstruktør: initialiserer Student med id, navn og epost.
    // Kalles fra programmet når en student registreres (ikke implementert i menyen ennå).
    public Student(string id, string navn, string epost)
        : base(navn, epost)   // Kaller konstruktør i Bruker
    {
        StudentID = id;
        KursListe = new List<Kurs>();
    }
}

// -------------------------------------------
// ANSATT
// -------------------------------------------
// Ansatt arver også fra Bruker.
public class Ansatt : Bruker
{
    // Unike felt for ansatte (oppgave krav)
    public string AnsattID { get; set; }
    public string Stilling { get; set; } // f.eks. foreleser, bibliotekar
    public string Avdeling { get; set; }

    // Konstruktør for Ansatt. Kan brukes når ansatte skal registreres.
    public Ansatt(string id, string navn, string epost,
        string stilling, string avdeling)
        : base(navn, epost)
    {
        AnsattID = id;
        Stilling = stilling;
        Avdeling = avdeling;
    }
}

// -------------------------------------------
// KURS
// -------------------------------------------
public class Kurs
{
    // Kursinformasjon (oppgave krav: kode, navn, studiepoeng, maks antall)
    public string Kode { get; set; }
    public string Navn { get; set; }
    public int Studiepoeng { get; set; }
    public int MaksPlasser { get; set; }

    // Liste over deltakere (studenter). Brukes ved påmelding og visning.
    public List<Student> Deltakere { get; set; }

    // Konstruktør: oppretter kursobjekt og initialiserer deltakerlisten.
    public Kurs(string kode, string navn, int studiepoeng, int maks)
    {
        Kode = kode;
        Navn = navn;
        Studiepoeng = studiepoeng;
        MaksPlasser = maks;
        Deltakere = new List<Student>();
    }
}

// -------------------------------------------
// BOK
// --------------------------------------------
public class Bok
{
    // Bok/medie-modell (oppgave krav)
    public int Id { get; set; }
    public string Tittel { get; set; }
    public string Forfatter { get; set; }
    public int Ar { get; set; }
    public int Antall { get; set; } // antall tilgjengelige eksempler

    // Konstruktør for Bok
    public Bok(int id, string tittel, string forfatter, int ar, int antall)
    {
        Id = id;
        Tittel = tittel;
        Forfatter = forfatter;
        Ar = ar;
        Antall = antall;
    }
}

// ---------------------------------------------
// PROGRAM
// ----------------------------------------------
class Program
{
    // Disse listene fungerer som enkel lagring i minnet.
    // Merk: I en reell applikasjon ville dette vært en database.
    // Her er de holdt i minnet for enkelhet (oppgave tillater enkel lagring).
    static List<Student> studenter = new List<Student>(); // lagrer registrerte studenter
    static List<Ansatt> ansatte = new List<Ansatt>();   // lagrer registrerte ansatte
    static List<Kurs> kursListe = new List<Kurs>();     // alle kurs
    static List<Bok> bibliotek = new List<Bok>();       // bokdatabasen
    // Lån og historikk
    static List<Laan> aktiveLaan = new List<Laan>();
    static List<Laan> historikk = new List<Laan>();

    static void Main(string[] args)
    {
        // Hovedmeny kjøres i en while-løkke.
        bool kjør = true;

        while (kjør)
        {
            Console.WriteLine("\n[1] Opprett kurs");
            Console.WriteLine("[2] Meld student til kurs");
            Console.WriteLine("[3] Meld av student fra kurs");
            Console.WriteLine("[4] Print kurs og deltagere");
            Console.WriteLine("[5] Søk på kurs");
            Console.WriteLine("[6] Registrer student");
            Console.WriteLine("[7] Registrer ansatt");
            Console.WriteLine("[8] Registrer bok");
            Console.WriteLine("[9] Lån bok");
            Console.WriteLine("[10] Returner bok");
            Console.WriteLine("[11] Vis aktive lån");
            Console.WriteLine("[12] Vis lånehistorikk");
            Console.WriteLine("[0] Avslutt");

            string valg = Console.ReadLine();

            // Switch brukes for å velge funksjon.
            switch (valg)
            {
                case "1": OpprettKurs(); break;
                case "2": MeldStudent(); break;
                case "3": MeldAvStudent(); break;
                case "4": PrintKurs(); break;
                case "5": SokKurs(); break;
                case "6": RegistrerStudent(); break;
                case "7": RegistrerAnsatt(); break;
                case "8": RegistrerBok(); break;
                case "9": LanBok(); break;
                case "10": ReturnerBok(); break;
                case "11": VisAktiveLaan(); break;
                case "12": VisHistorikk(); break;
                case "0": kjør = false; break;
            }
        }
    }

    // Modell for lån (binder bok til en låner og datoer)
    public class Laan
    {
        public Bok Bok { get; set; }
        public Bruker Laaner { get; set; }
        public DateTime LaanDato { get; set; }
        public DateTime? ReturnertDato { get; set; }
    }

    // Hjelpemetode: finn bruker (student eller ansatt) basert på id
    static Bruker FinnBruker(string id)
    {
        foreach (var s in studenter)
            if (s.StudentID == id)
                return s;
        foreach (var a in ansatte)
            if (a.AnsattID == id)
                return a;
        return null;
    }

    // Oppretter nytt kurs.
    static void OpprettKurs()
    {
        Console.Write("Kode: ");
        string kode = Console.ReadLine();

        Console.Write("Navn: ");
        string navn = Console.ReadLine();

        Console.Write("Studiepoeng: ");
        int sp = int.Parse(Console.ReadLine());

        Console.Write("Maks plasser: ");
        int maks = int.Parse(Console.ReadLine());

        // Oppretter og legger til kurs i kurslisten (krav: Opprette kurs)
        kursListe.Add(new Kurs(kode, navn, sp, maks));
    }

    // Registrerer ny student (krav: støtte brukere)
    static void RegistrerStudent()
    {
        Console.Write("StudentID: ");
        string id = Console.ReadLine();
        Console.Write("Navn: ");
        string navn = Console.ReadLine();
        Console.Write("Epost: ");
        string epost = Console.ReadLine();

        Student s = new Student(id, navn, epost);
        Console.Write("Er dette en utvekslingsstudent? (j/n): ");
        string svar = Console.ReadLine();
        if (!string.IsNullOrEmpty(svar) && svar.ToLower().StartsWith("j"))
        {
            Console.Write("Hjemuniversitet: ");
            s.HjemUniversitet = Console.ReadLine();
            Console.Write("Land: ");
            s.Land = Console.ReadLine();
            Console.Write("Periode (fra–til): ");
            s.Periode = Console.ReadLine();
        }
        studenter.Add(s);
        Console.WriteLine("Student registrert.");
    }

    // Registrerer ny ansatt
    static void RegistrerAnsatt()
    {
        Console.Write("AnsattID: ");
        string id = Console.ReadLine();
        Console.Write("Navn: ");
        string navn = Console.ReadLine();
        Console.Write("Epost: ");
        string epost = Console.ReadLine();
        Console.Write("Stilling: ");
        string stilling = Console.ReadLine();
        Console.Write("Avdeling: ");
        string avdeling = Console.ReadLine();

        ansatte.Add(new Ansatt(id, navn, epost, stilling, avdeling));
        Console.WriteLine("Ansatt registrert.");
    }

    // Melder student til kurs.
    static void MeldStudent()
    {
        Console.Write("StudentID: ");
        string id = Console.ReadLine();

        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Student funnetStudent = null;
        Kurs funnetKurs = null;

        // Søker gjennom listene med foreach.
        foreach (Student s in studenter)
            if (s.StudentID == id)
                funnetStudent = s;

        foreach (Kurs k in kursListe)
            if (k.Kode == kode)
                funnetKurs = k;

        // Hvis både student og kurs finnes, prøver vi å melde på
        if (funnetStudent != null && funnetKurs != null)
        {
            // Sjekker kapasitet før påmelding (krav: sjekk kapasitet)
            if (funnetKurs.Deltakere.Count < funnetKurs.MaksPlasser)
            {
                // Legger student i kursets deltakerliste
                funnetKurs.Deltakere.Add(funnetStudent);
                // Legger kurset i studentens kursliste
                funnetStudent.KursListe.Add(funnetKurs);
                Console.WriteLine("Student meldt på.");
            }
            else
            {
                Console.WriteLine("Kurset er fullt.");
            }
        }
        else
        {
            // Enkel feilmelding hvis enten student eller kurs ikke finnes
            Console.WriteLine("Student eller kurs ikke funnet.");
        }
    }

    // Melder student av et kurs (krav: kunne melde av)
    static void MeldAvStudent()
    {
        Console.Write("StudentID: ");
        string id = Console.ReadLine();
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Student funnetStudent = null;
        Kurs funnetKurs = null;

        foreach (Student s in studenter)
            if (s.StudentID == id)
                funnetStudent = s;

        foreach (Kurs k in kursListe)
            if (k.Kode == kode)
                funnetKurs = k;

        if (funnetStudent != null && funnetKurs != null)
        {
            if (funnetKurs.Deltakere.Contains(funnetStudent))
            {
                funnetKurs.Deltakere.Remove(funnetStudent);
                funnetStudent.KursListe.Remove(funnetKurs);
                Console.WriteLine("Student meldt av kurset.");
            }
            else
            {
                Console.WriteLine("Student er ikke påmeldt dette kurset.");
            }
        }
        else
        {
            Console.WriteLine("Student eller kurs ikke funnet.");
        }
    }

    // Printer kurs og alle deltakere.
    static void PrintKurs()
    {
        foreach (Kurs k in kursListe)
        {
            Console.WriteLine(k.Kode + " " + k.Navn);
            // Lister alle deltakere for hvert kurs (krav: liste kurs og deltakere)
            foreach (Student s in k.Deltakere)
                Console.WriteLine(" - " + s.Navn);
        }
    }

    // Søker etter kurs basert på kode eller navn.
    static void SokKurs()
    {
        Console.Write("Søk: ");
        string søk = Console.ReadLine();
        // Søker i kode eller navn (krav: søk basert på kriterier)
        foreach (Kurs k in kursListe)
            if (k.Kode.Contains(søk) || k.Navn.Contains(søk))
                Console.WriteLine(k.Kode + " " + k.Navn);
    }

    // Registrerer ny bok i biblioteket.
    static void RegistrerBok()
    {
        Console.Write("Id: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Tittel: ");
        string tittel = Console.ReadLine();

        Console.Write("Forfatter: ");
        string forfatter = Console.ReadLine();

        Console.Write("År: ");
        int ar = int.Parse(Console.ReadLine());

        Console.Write("Antall: ");
        int antall = int.Parse(Console.ReadLine());

        // Legger ny bok i biblioteket (krav: registrere bøker/medier)
        bibliotek.Add(new Bok(id, tittel, forfatter, ar, antall));
    }

    // Låner bok hvis tilgjengelig og knytter lånet til en bruker (krav)
    static void LanBok()
    {
        Console.Write("Bok id: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Låner ID (StudentID eller AnsattID): ");
        string brukerId = Console.ReadLine();

        Bok funnetBok = null;
        foreach (Bok b in bibliotek)
            if (b.Id == id)
                funnetBok = b;

        if (funnetBok == null)
        {
            Console.WriteLine("Bok ikke funnet.");
            return;
        }

        if (funnetBok.Antall <= 0)
        {
            Console.WriteLine("Ingen igjen.");
            return;
        }

        Bruker laaner = FinnBruker(brukerId);
        if (laaner == null)
        {
            Console.WriteLine("Låner ikke funnet. Registrer bruker først.");
            return;
        }

        // Opprett aktivt lån
        Laan laan = new Laan { Bok = funnetBok, Laaner = laaner, LaanDato = DateTime.Now, ReturnertDato = null };
        aktiveLaan.Add(laan);
        funnetBok.Antall--;
        Console.WriteLine("Bok lånt til: " + laaner.Navn);
    }

    // Returnerer bok og flytter lånet fra aktive til historikk (krav)
    static void ReturnerBok()
    {
        Console.Write("Bok id: ");
        int id = int.Parse(Console.ReadLine());
        Console.Write("Låner ID (StudentID eller AnsattID): ");
        string brukerId = Console.ReadLine();

        // Finn aktivt lån for denne bok og bruker
        Laan funnet = null;
        foreach (var l in aktiveLaan)
        {
            if (l.Bok.Id == id && ((l.Laaner is Student && ((Student)l.Laaner).StudentID == brukerId) || (l.Laaner is Ansatt && ((Ansatt)l.Laaner).AnsattID == brukerId)))
            {
                funnet = l;
                break;
            }
        }

        if (funnet == null)
        {
            Console.WriteLine("Aktivt lån ikke funnet for gitt bok og låner.");
            return;
        }

        funnet.ReturnertDato = DateTime.Now;
        historikk.Add(funnet);
        aktiveLaan.Remove(funnet);
        funnet.Bok.Antall++;
        Console.WriteLine("Bok returnert av: " + funnet.Laaner.Navn);
    }

    // Viser aktive lån
    static void VisAktiveLaan()
    {
        Console.WriteLine("Aktive lån:");
        foreach (var l in aktiveLaan)
        {
            Console.WriteLine($"Bok: {l.Bok.Tittel} (id:{l.Bok.Id}) - Lånt av: {l.Laaner.Navn} - Dato: {l.LaanDato}");
        }
    }

    // Viser lånehistorikk
    static void VisHistorikk()
    {
        Console.WriteLine("Lånehistorikk:");
        foreach (var l in historikk)
        {
            Console.WriteLine($"Bok: {l.Bok.Tittel} (id:{l.Bok.Id}) - Lånt av: {l.Laaner.Navn} - Lånt: {l.LaanDato} - Returnert: {l.ReturnertDato}");
        }
    }

    // Søker etter bok basert på tittel.
    static void SokBok()
    {
        Console.Write("Tittel: ");
        string søk = Console.ReadLine();
        // Enkel tittel-søk. Viser hvor mange som er tilgjengelig.
        foreach (Bok b in bibliotek)
            if (b.Tittel.Contains(søk))
                Console.WriteLine(b.Tittel + " (" + b.Antall + " tilgjengelig)");
    }

    // (Tidligere utdatert LanBok/ReturnerBok fjernet — bruker-lånefunksjonalitet er implementert ovenfor.)
}
