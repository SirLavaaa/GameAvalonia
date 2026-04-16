using GameAvalonia.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;

namespace GameAvalonia.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly GameContext db = new();

        public List<Models.Game> Games { get; set; } = new();
        public List<Models.Studio> Studios { get; set; } = new();
        public MainWindowViewModel()
        {
            LoadData();
        }
        private async void LoadData()
        {
            Games.Clear();
            Studios.Clear();
            foreach (var game in await db.Games.ToListAsync())
            { 
                Games.Add(game);
                Debug.WriteLine(game.Name);
            }
        }
    }
}
