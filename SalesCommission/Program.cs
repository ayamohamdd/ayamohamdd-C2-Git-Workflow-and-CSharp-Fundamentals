// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;


// ========== BUSINESS RULES ==========
const decimal BelowTargetThreshold = 50m;
const decimal TargetAchievedThreshold = 100m;
const decimal OutstandingThreshold = 150m;

const decimal NoCommissionRate = 0m;
const decimal LowCommissionRate = 0.02m;
const decimal MediumCommissionRate = 0.05m;
const decimal HighCommissionRate = 0.08m;

const decimal MaxReturnRateBeforeDeduction = 10m;
const decimal MaxReturnRateForBonus = 5m;
const decimal CommissionDeductionRate = 0.5m;
const decimal PerformanceBonusAmount = 2000m;
//========VALIDATION=========================
bool isValid = true;
string errorMessage = "";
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
    decimal targetAchievementPercentage = (netSales / monthlyTarget) * 100;
    decimal commissionRate;
    string performanceStatus;

    if (targetAchievementPercentage < BelowTargetThreshold)
    {
        commissionRate = NoCommissionRate;
        performanceStatus = "Needs Improvement";
    }
    else if (targetAchievementPercentage < TargetAchievedThreshold)
    {
        commissionRate = LowCommissionRate;
        performanceStatus = "Below Target";
    }
    else if (targetAchievementPercentage < OutstandingThreshold)
    {
        commissionRate = MediumCommissionRate;
        performanceStatus = "Target Achieved";
    }
    else
    {
        commissionRate = HighCommissionRate;
        performanceStatus = "Outstanding";
    }
    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = 0m;

    if (grossSales > 0m)
    {
        returnRate = returnedProducts / grossSales * 100m;
    }
    decimal commissionDeduction = 0m;

    if (returnRate > MaxReturnRateBeforeDeduction)
    {
        commissionDeduction = originalCommission * CommissionDeductionRate;
    }
    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;

    if (targetAchievementPercentage >= OutstandingThreshold && returnRate <= MaxReturnRateForBonus)
    {
        performanceBonus = PerformanceBonusAmount;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    //==============REPORT=========================
    const int ReportWidth = 52;
    string mainSeparator = new string('=', ReportWidth);
    string sectionSeparator = new string('-', ReportWidth);

    Console.WriteLine(mainSeparator);
    Console.WriteLine("         MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine(mainSeparator);
    Console.WriteLine($"{"Employee Name",-22}: {employeeName}");
    Console.WriteLine($"{"Basic Salary",-22}: {basicSalary:N2} EGP");
    Console.WriteLine(sectionSeparator);
    Console.WriteLine($"{"Gross Sales",-22}: {grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Products",-22}: {returnedProducts:N2} EGP");
    Console.WriteLine($"{"Net Sales",-22}: {netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target",-22}: {monthlyTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement",-22}: {targetAchievementPercentage:N2}%");
    Console.WriteLine($"{"Return Rate",-22}: {returnRate:N2}%");
    Console.WriteLine(sectionSeparator);
    Console.WriteLine($"{"Commission Rate",-22}: {commissionRate * 100m:N0}%");
    Console.WriteLine($"{"Original Commission",-22}: {originalCommission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction",-22}: {commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission",-22}: {finalCommission:N2} EGP");
    Console.WriteLine($"{"Performance Bonus",-22}: {performanceBonus:N2} EGP");
    Console.WriteLine(sectionSeparator);
    Console.WriteLine($"{"Final Compensation",-22}: {finalCompensation:N2} EGP");
    Console.WriteLine($"{"Performance Status",-22}: {performanceStatus}");
    Console.WriteLine(mainSeparator);

}
else
{
    Console.WriteLine("Error: {0}", errorMessage);
}

       
   