using System.Net;
using System.Numerics;
// Version 1.1
class Program {

static void Main(){
//1- Array of 5 Students Names
string [] names = new string [5] {"Mohamed","Ali","Luffy","Zoro","Sanji"};

string [] subjects = new string [3] {"Arabic", "Math", "English"};

//2-2D Array of 5 Students & 3 Subjects
string [,] students = new string [5, 4]; // 5 Students & 3 Subjects

students [0, 0] = names[0];
students [1, 0] = names[1];
students [2, 0] = names[2];
students [3, 0] = names[3];
students [4, 0] = names[4];

students [0, 1] = students [1, 1] = students [2, 1] = students [3, 1] = students [4, 1] = subjects[0]; // -Arabic
students [0, 2] = students [1, 2] = students [2, 2] = students [3, 2] = students [4, 2] = subjects[1]; // -Math
students [0, 3] = students [1, 3] = students [2, 3] = students [3, 3] = students [4, 3] = subjects[2]; // -English

/*   names
-      0     [   1         2          3   ]     <-Subjectss
0-> Mohamed    Arabic     Math     English
1-> "Ali"      Arabic     Math     English
2-> "Luffy"    Arabic     Math     English
3-> "Zoro"     Arabic     Math     English
4-> "Sanji"    Arabic     Math     English
*/
//-------------

//-Grades of 5 Students[0,1,2,3,4] in 3-Subjects[0,1,2]
double [,] grade = new double [5,3];
grade [0, 0] = 80;
grade [0, 1] = 72.5;
grade [0, 2] = 60.0;

grade [1, 0] = 90;
grade [1, 1] = 62.5;
grade [1, 2] = 55;

grade [2, 0] = 83;
grade [2, 1] = 52.5;
grade [2, 2] = 66.0;

grade [3, 0] = 81.2;
grade [3, 1] = 75.3;
grade [3, 2] = 90.3;

grade [4, 0] = 30;
grade [4, 1] = 65.5;
grade [4, 2] = 88.0;

//3- Avgerage Grade for each student in all 3-subjects
double [] AvgGrade = new double [5];

for(int i = 0; i < 5; i++)
            {
                AvgGrade[i] = (grade[i,0]+grade[i,1]+grade[i,2])/3;
            }
 /*           
AvgGrade[0] = (grade[0,0]+grade[0,1]+grade[0,2])/3;
AvgGrade[1] = (grade[1,0]+grade[1,1]+grade[1,2])/3;
AvgGrade[2] = (grade[2,0]+grade[2,1]+grade[2,2])/3;
AvgGrade[3] = (grade[3,0]+grade[3,1]+grade[3,2])/3;
AvgGrade[4] = (grade[4,0]+grade[4,1]+grade[4,2])/3;
*/

for(int i = 0; i< 5; i++)
Console.WriteLine($"Student: {students [i, 0] } ,Average Grade : {AvgGrade[i]}");


//4- BONUS(1) Extra Activity , I Make 2 Activity with grade 1.5, 2.5.
double [][] ExtraActivite = new double [5][];

    for(int i = 0; i< 5; i++)
       ExtraActivite[i] = new double[2] {1.5, 2.5}; // Every Student Have Two Activity Of Grades 1.5, 2.5.

/*
    // 1-Extra Activity
    ExtraActivite [1][0] = 1.5;
    ExtraActivite [1][0] = 1.5;
    ExtraActivite [2][0] = 1.5;
    ExtraActivite [3][0] = 1.5;
    ExtraActivite [4][0] = 1.5;

    // 2-Extra Activity
    ExtraActivite [0][1] = 2.5;
    ExtraActivite [1][1] = 2.5;
    ExtraActivite [2][1] = 2.5;
    ExtraActivite [3][1] = 2.5;
    ExtraActivite [4][1] = 2.5;
*/

double [] total = new double [5];

for(int i = 0; i < 5; i++){
    for(int j = 0; j < 2; j++)
            {
               total[i] = total[i] + ExtraActivite [i][j] ;  // total = sum of all Extra Activites .
               }

               total[i] = total[i]+ AvgGrade[i];             // total = sum of all Extra Activites + Average Grade.
               }


for(int i = 0; i< 5; i++)
Console.WriteLine($"Student: {students [i, 0] } ,Total : {total[i]} %");

//5- Add Bonus Using Ref.
AddBonus(ref AvgGrade,0,5);
        Console.WriteLine($"Grade After Bonus: {AvgGrade[0]}");


//6- min-max using out.
minMax (AvgGrade, out double min, out double max);
Console.WriteLine($"Min: {min},Max: {max}");


//7-highest & lowest Summary using in
gradeSummary(AvgGrade,in min ,in max); //(AvgGrade, AvgGrade[0] , AvgGrade[AvgGrade.legnth-1]) 

//8- class Avg Using Var & observe the error
   // -1st way
    Console.Write("Enter Average of Class Grades: ");
    bool isDouble = double.TryParse(Console.ReadLine(),out var classAvg);
    Console.WriteLine("The Input is Double? ->" + isDouble);

/* //-2nd Way

    try
        {
            Console.Write("Enter Average of Class Grades: ");

            var classAvg = double.Parse(Console.ReadLine());    
            Console.WriteLine($"Class Average: {classAvg}");
        }
    catch (FormatException classAvg)
        {
            Console.WriteLine("ERROR String Format");
        }
    catch 
        {
            Console.WriteLine("ERROR");
        }
*/

//9- Dynamic Var + uppercase print
dynamic x = 25;
x = "Twenty Five";
Console.WriteLine("Dynamic Var: "+ x.ToUpper());


//10,11,12- : ask for grade ,Try catch, finally
Console.Write("Enter A Grade For Validation: ");
    try {
        double score =  double.Parse(Console.ReadLine());
         
        }
    catch (FormatException score)
        {
         Console.WriteLine("ERROR NOT A DOUBLE VALUE!");
        }
    finally
        {
            Console.WriteLine("Validation Complete");
        }



//13- copy int nun & change the copy and see if the original int changed
// PASS BY VALUE [STACK]

int num1 = 10501;
int num2 = num1;
num2 = 10000;
Console.WriteLine($"Number1: {num1}, the changed Number2: {num2}");


//14- copy int grade array in another int array and see if change in the copy array change the original.
//PASS BY REFERECE [HEAP]

int [] grade1 = new int [5]{60,70,80,90,100};
int[] arr2 = new int [5];
arr2 = grade1;
arr2[0] = 50;
Console.WriteLine($"Grade1[0]: {grade1[0]}, The Copy Array: {arr2[0]}");


}



//5- Add Bonus Using Ref.
static void AddBonus (ref double[] grade, int i, double bonus) // (grade array, the index of student, bonus)
    {       
        
        grade[i] = grade[i] + bonus; // grade : can be total[i] OR AvgGrade[i];
        Console.WriteLine($"Grade of The Student After Bonus: {grade[i]:F2}");
    }


//6- min-max using out.
static void minMax (double[] grade, out double min, out double max)
    {
        min = grade [0];
        max = grade [grade.Length-1];
        
        for (int i = 0; i< grade.Length; i++)
        {
            
            if (min > grade[i])
            {
                min = grade [i];
            }
            
            if (max < grade[i])
            {
                max = grade [i];
            }  
        }
    }
    
    
//7-highest & lowest Summary using in
static void gradeSummary(double[] grade, in double high,in double low)
    {
        Console.WriteLine("****Summmary of Grades****");
        Console.WriteLine($"The Highest Student's Grade: {high} || The Lowest Student's Grade: {high}");
      
    }

}