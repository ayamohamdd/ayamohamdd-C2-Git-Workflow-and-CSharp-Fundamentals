// ========== EMPLOYEE DATA ==========
String employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

//========VALIDATION=========================
bool isValid = true;
String errorMessage = "";
if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";

}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}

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

    decimal returnRate = 0m;

    if (grossSales > 0m)
    {
        returnRate = returnedProducts / grossSales * 100m;
    }
    decimal commissionDeduction = 0m;

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.5m;
    }
    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;

    if (targetAchievementPercentage >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    string performanceStatus;

    if (targetAchievementPercentage >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievementPercentage >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievementPercentage >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    //==============REPORT=========================
    Console.WriteLine("====================================================");
    Console.WriteLine("===========MONTHLY SALES COMPENSATION REPORT=========");
    Console.WriteLine("====================================================");
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine($"Basic Salary: :{basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement : {targetAchievementPercentage:N2}%");
    Console.WriteLine($"Return Rate : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate : {commissionRate * 100m:N0}%");
    Console.WriteLine($"Original Commission : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status : {performanceStatus}");

}
else
{
    Console.WriteLine("Error: {0}", errorMessage);
}

       
   