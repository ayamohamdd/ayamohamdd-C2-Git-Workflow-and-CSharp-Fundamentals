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

    if (basicSalary < 0)
    {
        isValid = false;
        errorMessage = "Basic salary cannot be negative";

    }else if (grossSales < 0)
    {
        isValid = false;
        errorMessage = "Gross sales cannot be negative";
    }
    else if (returnedProducts < 0)
    {
        isValid = false;
        errorMessage = "Returned products value cannot be negative";
    }
    else if(returnedProducts > grossSales)
    {
        isValid = false;
        errorMessage = "Returned products value cannot exceed gross sales";
    }else if(monthlyTarget <= 0)
    {
        isValid = false;
        errorMessage = "Monthly target must be greater than zero.";
    }
    
    //==============REPORT=========================
    Console.WriteLine("Employee Name: {0}", employeeName);
    Console.WriteLine("Net Sales: {0}", netSales);

}
else
{
    Console.WriteLine("Error: {0}", errorMessage);
}

       
   