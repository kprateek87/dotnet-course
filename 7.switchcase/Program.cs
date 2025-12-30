string sku = "01-MN-L";

string[] product = sku.Split('-');

string type = "";
string color = "";
string size = "";

switch (product[0])
{
    case "01": type = "Sweat shirt"; break;
    case "02": type = "T-Shirt"; break;
    case "03": type = "Sweat pants"; break;
    default: type = "Other"; break;
}

switch (product[2])
{
    case "S": size = "Small"; break;
    case "M": size = "Medium"; break;
    case "L": size = "Large"; break;
    default: size = "One Size Fits All"; break;
}

switch (product[1])
{
    case "MN": color = "Maroon"; break;
    case "BL": color = "Black"; break;
    default: color = "One Size Fits All"; break;
}


Console.WriteLine($"Product: {size} {color} {type}");