using Microsoft.Maui.Controls;
using System;

namespace SorochanLab4Var19
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            ScrollView scrollView = new ScrollView();

            StackLayout mainStack = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                Spacing = 20,
                Padding = new Thickness(10)
            };

            StackLayout stackCenter = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Spacing = 10
            };

            Label labelCenter = new Label
            {
                Text = "Прізвище: Сорочан Максим\nЛабораторна робота №4\nВаріант 19",
                BackgroundColor = Colors.LightBlue,
                TextColor = Colors.Green,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                FontSize = 16
            };

            Frame frameCenter = new Frame
            {
                BackgroundColor = Colors.Yellow,
                HeightRequest = 200,
                WidthRequest = 200,
                CornerRadius = 0,
                Content = new Image
                {
                    Source = "sverhnovaya.jpeg", 
                    Aspect = Aspect.Fill
                }
            };

            stackCenter.Children.Add(labelCenter);
            stackCenter.Children.Add(frameCenter);
            mainStack.Children.Add(stackCenter); 

            StackLayout stackEnd = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.End,
                VerticalOptions = LayoutOptions.End, 
                Spacing = 10
            };

            Frame frameEnd = new Frame
            {
                BackgroundColor = Colors.Yellow,
                HeightRequest = 200,
                WidthRequest = 200,
                CornerRadius = 0,
                Content = new Image
                {
                    Source = ImageSource.FromUri(new Uri("https://naked-science.ru/wp-content/uploads/2018/02/field_image_62167389.jpg")),
                    Aspect = Aspect.AspectFit
                }
            };
            stackEnd.Children.Add(frameEnd);
            mainStack.Children.Add(stackEnd); 

            StackLayout stackStart = new StackLayout
            {
                Orientation = StackOrientation.Vertical,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start, 
                Spacing = 10
            };

            Frame frameStart = new Frame
            {
                BackgroundColor = Colors.Yellow,
                HeightRequest = 200,
                WidthRequest = 200,
                CornerRadius = 0,
                Content = new Image
                {
                    
                    Source = ImageSource.FromResource("SorochanLab4Var19.3Iatlas.jpg"),
                    Aspect = Aspect.AspectFill
                }
            };

            stackStart.Children.Add(frameStart);
			mainStack.Children.Add(stackStart); 
			
            scrollView.Content = mainStack;
            Content = scrollView;
        }
    }
}