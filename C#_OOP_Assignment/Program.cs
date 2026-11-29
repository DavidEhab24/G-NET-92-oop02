using C__OOP_Assignment;
using System.Reflection.Emit;

#region DeliveryAddress Struct (Value Object)

// public struct DeliveryAddress
// {
//     public string Street { get; set; }
//     public string City { get; set; }
//     public string Country { get; set; }

//     public DeliveryAddress(string street, string city, string country)
//     {
//         Street = string.IsNullOrWhiteSpace(street)
//             ? throw new ArgumentException("Street cannot be empty.")
//             : street.Trim();

//         City = string.IsNullOrWhiteSpace(city)
//             ? throw new ArgumentException("City cannot be empty.")
//             : city.Trim();

//         Country = string.IsNullOrWhiteSpace(country)
//             ? throw new ArgumentException("Country cannot be empty.")
//             : country.Trim();
//     }

//     public override string ToString() => $"{Street}, {City}, {Country}";
// }

#endregion
#region Base Shipment Class
// public class StandardShipment : Shipment
// {
//     public StandardShipment()
//     {
//     }

//     public StandardShipment(
//         string trackingCode,
//         string description,
//         decimal weight,
//         decimal deliveryFee,
//         DeliveryAddress destination = default)
//         : base(trackingCode, description, weight, deliveryFee, destination)
//     {
//     }

//     public override void PrintShipment()
//     {
//         Console.WriteLine("Standard Shipment");
//         Console.WriteLine();
//         base.PrintShipment();
//     }
// }
// #endregion

// #region ExpressShipment Class
// public class ExpressShipment : Shipment
// {
//     private decimal _extraFee;

//     public decimal ExtraFee
//     {
//         get => _extraFee;
//         set
//         {
//             if (value < 0)
//                 throw new ArgumentOutOfRangeException(nameof(ExtraFee), "ExtraFee must be greater than or equal to 0.");
//             _extraFee = value;
//         }
//     }

//     public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

//     public ExpressShipment()
//     {
//     }

//     public ExpressShipment(
//         string trackingCode,
//         string description,
//         decimal weight,
//         decimal deliveryFee,
//         decimal extraFee,
//         DeliveryAddress destination = default)
//         : base(trackingCode, description, weight, deliveryFee, destination)
//     {
//         ExtraFee = extraFee;
//     }

//     public override void PrintShipment()
//     {
//         Console.WriteLine("Express Shipment");
//         Console.WriteLine();
//         Console.WriteLine($"Tracking Code : {TrackingCode}");
//         Console.WriteLine($"Description   : {Description}");
//         Console.WriteLine($"Weight        : {Weight:0.##} KG");
//         Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
//         Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
//         if (!string.IsNullOrWhiteSpace(Destination.City) || !string.IsNullOrWhiteSpace(Destination.Country))
//             Console.WriteLine($"Destination   : {Destination}");
//         Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
//     }
// }
// #endregion

// #region InternationalShipment Class
// public class InternationalShipment : Shipment
// {
//     private string _destinationCountry = null!;
//     private decimal _customsFee;

//     public string DestinationCountry
//     {
//         get => _destinationCountry;
//         set
//         {
//             if (string.IsNullOrWhiteSpace(value))
//                 throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");
//             _destinationCountry = value.Trim();
//         }
//     }

//     public decimal CustomsFee
//     {
//         get => _customsFee;
//         set
//         {
//             if (value < 0)
//                 throw new ArgumentOutOfRangeException(nameof(CustomsFee), "CustomsFee must be greater than or equal to 0.");
//             _customsFee = value;
//         }
//     }

//     public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

//     public InternationalShipment()
//     {
//     }

//     public InternationalShipment(
//         string trackingCode,
//         string description,
//         decimal weight,
//         decimal deliveryFee,
//         string destinationCountry,
//         decimal customsFee,
//         DeliveryAddress destination = default)
//         : base(trackingCode, description, weight, deliveryFee, destination)
//     {
//         DestinationCountry = destinationCountry;
//         CustomsFee = customsFee;
//     }

//     public override void PrintShipment()
//     {
//         Console.WriteLine("International Shipment");
//         Console.WriteLine();
//         Console.WriteLine($"Tracking Code      : {TrackingCode}");
//         Console.WriteLine($"Description        : {Description}");
//         Console.WriteLine($"Weight             : {Weight:0.##} KG");
//         Console.WriteLine($"Delivery Fee       : {DeliveryFee:0.##} EGP");
//         Console.WriteLine($"Destination Country: {DestinationCountry}");
//         Console.WriteLine($"Customs Fee        : {CustomsFee:0.##} EGP");
//         if (!string.IsNullOrWhiteSpace(Destination.City) || !string.IsNullOrWhiteSpace(Destination.Country))
//             Console.WriteLine($"Destination        : {Destination}");
//         Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
//     }
// }
// #endregion
#endregion
#region DeliveryCenter Class
// public class DeliveryCenter : DeliveryCenterBase
// {
//     private const int MaxCapacity = 20;
//     private readonly Shipment[] _shipments = new Shipment[MaxCapacity];
//     private int _count;

//     public string CenterName
//     {
//         get => CenterName;
//         set
//         {
//             if (string.IsNullOrWhiteSpace(value))
//                 throw new ArgumentException("CenterName cannot be null, empty, or whitespace.");
//             CenterName = value.Trim();
//         }
//     }

//     public int Count => _count;

//     public DeliveryCenter()
//     {
//     }

//     public DeliveryCenter(string centerName)
//     {
//         CenterName = centerName;
//     }

//     #region Indexers

//     #endregion
//     #region Shipment Management Methods

//     public bool RemoveShipment(string trackingCode)
//     {
//         if (string.IsNullOrWhiteSpace(trackingCode))
//             return false;

//         string target = trackingCode.Trim();
//         int foundIndex = -1;

//         for (int i = 0; i < _count; i++)
//         {
//             if (string.Equals(_shipments[i].TrackingCode, target, StringComparison.OrdinalIgnoreCase))
//             {
//                 foundIndex = i;
//                 break;
//             }
//         }

//         if (foundIndex == -1)
//             return false;

//         for (int i = foundIndex; i < _count - 1; i++)
//         {
//             _shipments[i] = _shipments[i + 1];
//         }

//         _shipments[_count - 1] = null!;
//         _count--;
//         return true;
//     }

//     public void PrintAllShipments()
//     {
//         Console.WriteLine("================================================");
//         Console.WriteLine($"Delivery Center : {CenterName}");
//         Console.WriteLine("================================================");

//         if (_count == 0)
//         {
//             Console.WriteLine("No shipments available.");
//             Console.WriteLine();
//             return;
//         }

//         for (int i = 0; i < _count; i++)
//         {
//             _shipments[i].PrintShipment();
//             if (i < _count - 1)
//             {
//                 Console.WriteLine();
//                 Console.WriteLine("------------------------------------------------");
//                 Console.WriteLine();
//             }
//         }
//         Console.WriteLine();
//     }
//     #endregion
// }
#endregion
#region Read Delivery Center Name
// Console.Write("Enter Delivery Center Name: ");
// string centerName = Console.ReadLine() ?? "Default Center";
// var center = new DeliveryCenter(centerName);
// Console.WriteLine();
// #endregion

// #region Read & Add StandardShipment
// Console.WriteLine("--- Enter Standard Shipment Details ---");
// Console.Write("Tracking Code: ");
// string stdCode = Console.ReadLine() ?? "";

// Console.Write("Description: ");
// string stdDesc = Console.ReadLine() ?? "";

// Console.Write("Weight (KG): ");
// decimal stdWeight = decimal.Parse(Console.ReadLine() ?? "1");

// Console.Write("Delivery Fee (EGP): ");
// decimal stdFee = decimal.Parse(Console.ReadLine() ?? "0");

// var standardShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee);
// if (center.AddShipment(standardShipment))
// {
//     Console.WriteLine("Shipment Added Successfully.");
// }

// Console.WriteLine();
// #endregion

// #region Read & Add ExpressShipment
// Console.WriteLine("--- Enter Express Shipment Details ---");
// Console.Write("Tracking Code: ");
// string expCode = Console.ReadLine() ?? "";

// Console.Write("Description: ");
// string expDesc = Console.ReadLine() ?? "";

// Console.Write("Weight (KG): ");
// decimal expWeight = decimal.Parse(Console.ReadLine() ?? "1");

// Console.Write("Delivery Fee (EGP): ");
// decimal expFee = decimal.Parse(Console.ReadLine() ?? "0");

// Console.Write("Extra Fee (EGP): ");
// decimal expExtraFee = decimal.Parse(Console.ReadLine() ?? "0");

// var expressShipment = new ExpressShipment(expCode, expDesc, expWeight, expFee, expExtraFee);
// if (center.AddShipment(expressShipment))
//     Console.WriteLine("Shipment Added Successfully.");
// Console.WriteLine();
// #endregion

// #region Read & Add InternationalShipment
// Console.WriteLine("--- Enter International Shipment Details ---");
// Console.Write("Tracking Code: ");
// string intlCode = Console.ReadLine() ?? "";

// Console.Write("Description: ");
// string intlDesc = Console.ReadLine() ?? "";

// Console.Write("Weight (KG): ");
// decimal intlWeight = decimal.Parse(Console.ReadLine() ?? "1");

// Console.Write("Delivery Fee (EGP): ");
// decimal intlFee = decimal.Parse(Console.ReadLine() ?? "0");

// Console.Write("Destination Country: ");
// string intlCountry = Console.ReadLine() ?? "";

// Console.Write("Customs Fee (EGP): ");
// decimal intlCustomsFee = decimal.Parse(Console.ReadLine() ?? "0");

// var internationalShipment = new InternationalShipment(
//     intlCode, intlDesc, intlWeight, intlFee, intlCountry, intlCustomsFee);

// if (center.AddShipment(internationalShipment))
//     Console.WriteLine("Shipment Added Successfully.");
// Console.WriteLine();
// #endregion

// #region Print All Shipments
// center.PrintAllShipments();
// #endregion

// #region Search Shipment by TrackingCode Indexer
// Console.Write("Enter Tracking Code to Search: ");
// string searchCode = Console.ReadLine() ?? "";

// if ((Shipment?)center[searchCode] != null)
// {
//     Console.WriteLine("Shipment Found:");
//     Shipment shipment = (Shipment?)center[searchCode];
//     Shipment searchedShipment = shipment;
//     searchedShipment.PrintShipment();
// }
// else
// {
//     Console.WriteLine("Shipment Not Found.");
// }
// Console.WriteLine();
// #endregion

// #region Remove Shipment & Print Remaining
// Console.Write("Enter Tracking Code to Remove: ");
// string removeCode = Console.ReadLine() ?? "";

// if (center.RemoveShipment(removeCode))
//     Console.WriteLine("Shipment Removed Successfully.");
// else
//     Console.WriteLine("Shipment Not Found.");

// Console.WriteLine();
// Console.WriteLine("================================================");
// Console.WriteLine("Remaining Shipments");
// Console.WriteLine("================================================");
// center.PrintAllShipments();
// #endregion
#endregion

