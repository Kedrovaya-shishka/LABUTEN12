using LABUTEN12.Models;
using Microsoft.Win32;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LABUTEN12.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly FileService fileService = new FileService();
        private string result;
        public string Result
        {
            get => result;
            set
            {
                result = value;
                OnPropertyChanged();
            }
        }
        public ICommand OpenFileCommand { get; }
        public MainViewModel()
        {
            OpenFileCommand = new RelayCommand(_ => OpenFile());
        }
        private void OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                var numbers = fileService.ReadNumbers(dialog.FileName);
                var evenPositions = numbers
                    .Where((value, index) => (index + 1) % 2 == 0)
                    .ToList();
                Result = evenPositions.Count > 0
                    ? evenPositions.Min().ToString()
                    : "Нет данных";
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}