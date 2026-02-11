//  Purchase Discount 
  // (1)
 


Console.WriteLine("Enter Bill Amount: ");
double billAmount = Convert.ToDouble(Console.ReadLine());

double finalPrice;

 
if (billAmount >= 500)
{
    finalPrice = billAmount - (billAmount * 0.20);
}
else if (billAmount >= 300)
{
    finalPrice = billAmount - (billAmount * 0.10);
}
else
{
    finalPrice = billAmount;
}
  
Console.WriteLine("Final Price: " + finalPrice);


// (2)
/*
Console.WriteLine("Enter the invoice Amount: ");
double amount = Convert.ToDouble(Console.ReadLine());


if(amount <= 0)
{
    Console.WriteLine($"Invalid amount: {amount}");
}
else if (amount >= 500)
{
    double discountAmount = (amount * 0.2);
    double finalAmount = amount - discountAmount;
    Console.WriteLine($"The Final amount after discount (20%) : {finalAmount}");
}
else if (amount < 500 && amount >= 300)
{
    double discountAmount = (amount * 0.1);
    double finalAmount = amount - discountAmount;
    Console.WriteLine($"The Final amount after discount (10%) : {finalAmount}");
}
else

{
    Console.WriteLine($"The Final amount :{amount}");
}


*/








