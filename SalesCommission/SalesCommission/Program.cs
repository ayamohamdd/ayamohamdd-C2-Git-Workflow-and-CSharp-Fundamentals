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
    decimal targetAchievementPercentage = (decimal)(netSales / monthlyTarget) * 100;
    decimal commissionRate;

    if (targetAchievementPercentage < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievementPercentage < 100m)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievementPercentage < 150m)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;

    //==============REPORT=========================
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0}", netSales);
}
else
{
    Console.WriteLine("Error: {0}", errorMessage);
}

       
   