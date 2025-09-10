using FruitDemo.Models;
using System.Collections.ObjectModel;

namespace FruitDemo.ViewModels;

public class MainPageViewModel
{
    public ObservableCollection<FruitInformation> PapayaInfo { get; set; } = [
        new() { Micronutrient = "Vitamin C", Percentage = 101 },
        new() { Micronutrient = "Vitamin A", Percentage = 19 },
        new() { Micronutrient = "Calcium", Percentage = 2 },
        new() { Micronutrient = "Magnesium", Percentage = 5 },
        new() { Micronutrient = "Potassium", Percentage = 5 }
    ];
}
