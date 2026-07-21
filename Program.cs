using Alunos;

string firstName = "Tiago";
string secondName = "Mertens";
int idade = 24;

string message = $"Hello {firstName} {secondName}! Idade: {idade}";

string greeting = "     Hello world!        ";

Console.WriteLine(message);

string trimmedGreeting = greeting.TrimStart();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.TrimEnd();
Console.WriteLine($"[{trimmedGreeting}]");

trimmedGreeting = greeting.Trim();
Console.WriteLine($"[{trimmedGreeting}]");


int fahrenheit  = 94;

decimal celsius = ((fahrenheit - 32m) * (5m/9m));

Console.WriteLine("The temperature is " + celsius + " Celsius.");

// Alunos
Aluno sophia = new Aluno();
Aluno nicolas = new Aluno();
Aluno zahirah1 = new Aluno();
Aluno jeong = new Aluno();

// Setar nomes
sophia.setNome("Sophia");
nicolas.setNome("Nicolas");
zahirah1.setNome("Zahirah");
jeong.setNome("Jeong");

// Setar notas
sophia.setNota();
nicolas.setNota();
zahirah1.setNota();
jeong.setNota();

CalcularMedia(sophia);
CalcularMedia(nicolas);
CalcularMedia(zahirah1);
CalcularMedia(jeong);

void CalcularMedia(Aluno aluno)
{
    decimal notaMaxima = (aluno.getNota(0) + aluno.getNota(1) + aluno.getNota(2) + aluno.getNota(3) + aluno.getNota(4)) / 5m;
    Console.WriteLine($"{aluno.getNome()} - Nota máxima: " + notaMaxima);

    if(notaMaxima < 6)
    {
        Console.WriteLine($"{aluno.getNome()} está reprovado!");
    }
    else
    {
        Console.WriteLine($"{aluno.getNome()} está aprovado!");
    }
}

string studentName = "Sophia Johnson";
string course1Name = "English 101";
string course2Name = "Algebra 101";
string course3Name = "Biology 101";
string course4Name = "Computer Science I";
string course5Name = "Psychology 101";

int course1Credit = 3;
int course2Credit = 3;
int course3Credit = 4;
int course4Credit = 4;
int course5Credit = 3;

int gradeA = 4;
int gradeB = 3;

int course1Grade = gradeA;
int course2Grade = gradeB;
int course3Grade = gradeB;
int course4Grade = gradeB;
int course5Grade = gradeA;

int totalCreditHours = 0;
totalCreditHours += course1Credit;
totalCreditHours += course2Credit;
totalCreditHours += course3Credit;
totalCreditHours += course4Credit;
totalCreditHours += course5Credit;

int totalGradePoints = 0;
totalGradePoints += course1Credit * course1Grade;
totalGradePoints += course2Credit * course2Grade;
totalGradePoints += course3Credit * course3Grade;
totalGradePoints += course4Credit * course4Grade;
totalGradePoints += course5Credit * course5Grade;

decimal gradePointAverage = (decimal) totalGradePoints/totalCreditHours;

int leadingDigit = (int) gradePointAverage;
int firstDigit = (int) (gradePointAverage * 10 ) % 10;
int secondDigit = (int) (gradePointAverage * 100 ) % 10;

Console.WriteLine($"Student: {studentName}\n");
Console.WriteLine("Course\t\t\tGrade\tCredit Hours");

Console.WriteLine($"{course1Name}\t\t{course1Grade}\t\t{course1Credit}");
Console.WriteLine($"{course2Name}\t\t{course2Grade}\t\t{course2Credit}");
Console.WriteLine($"{course3Name}\t\t{course3Grade}\t\t{course3Credit}");
Console.WriteLine($"{course4Name}\t{course4Grade}\t\t{course4Credit}");
Console.WriteLine($"{course5Name}\t\t{course5Grade}\t\t{course5Credit}");

Console.WriteLine($"\nFinal GPA:\t\t{leadingDigit}.{firstDigit}{secondDigit}");