using System;
using System.Collections.Generic;
namespace Lab4_Composite
{
    public interface IMenuComponent{
        void Display(string indent = "");}
    public class MenuItem : IMenuComponent{
        private readonly string _name;
        public MenuItem(string name) => _name = name;
        public void Display(string indent = "") => Console.WriteLine($"{indent}  └── Пункт меню: {_name}");}
    public class MenuCategory : IMenuComponent{
        private readonly List<IMenuComponent> _children = new List<IMenuComponent>();
        private readonly string _name;
        public MenuCategory(string name) => _name = name;
        public void Add(IMenuComponent component) => _children.Add(component);
        public void Display(string indent = ""){
            Console.WriteLine($"{indent} Категорія меню: {_name}");
            foreach (var child in _children){
                child.Display(indent + "    ");}}}
    class Program{
        static void Main(string[] args){
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("--- Тестування патерну Composite ---");
            MenuCategory mainMenu = new MenuCategory("Головне меню");
            MenuCategory settingsMenu = new MenuCategory("Налаштування");
            settingsMenu.Add(new MenuItem("Профіль користувача"));
            settingsMenu.Add(new MenuItem("Зміна паролю"));
            mainMenu.Add(new MenuItem("Домашня сторінка"));
            mainMenu.Add(settingsMenu);
            mainMenu.Add(new MenuItem("Вихід"));
            mainMenu.Display();}}}
