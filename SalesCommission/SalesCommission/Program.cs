// ========== EMPLOYEE DATA ==========
String employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

//========VALIDATION=========================
bool isValid = true;
String errorMessage = "";

if (isValid)
{
    // =============CALCULATIONS=================
    decimal netSales = grossSales - returnedProducts;
    double targetAchievementPercentage = (double)(netSales / monthlyTarget) * 100;

    //==============REPORT=========================
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0}", netSales);
}
else
{
    Console.WriteLine("Error: {0}", errorMessage);
}

       
   