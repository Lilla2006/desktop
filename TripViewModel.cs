using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WpfApp2.DbMysqlModels;
using WpfApp2.Repo;

namespace WpfApp2.ViewModel
{
    public partial class TripViewModel : ObservableObject
    {
        private readonly TripRepo _repo = new TripRepo();

        [ObservableProperty]
        private ObservableCollection<TripJavitva> _trips;

        [ObservableProperty]
        private string _totalDeposit;

        [ObservableProperty]
        private TripJavitva? _selectedTrip;

        [ObservableProperty]
        private TripJavitva _editedTrip;

        [ObservableProperty]
        private TripJavitva _newTrip;

        public TripViewModel()
        {
            RefreshData();

            int? totalDeposit = _repo.TotalDeposit();
            TotalDeposit = $"{totalDeposit} Ft";
        }

        partial void OnSelectedTripChanged(TripJavitva? value)
        {
            if (value != null)
            {
                EditedTrip = new TripJavitva
                {
                    Id = value.Id,
                    Name = value.Name,
                    PaidAmount = value.PaidAmount
                };
            }
        }

        [RelayCommand]
        private void DeleteSelectedTrip()
        {
            if (SelectedTrip != null)
            {
                _repo.Remove(SelectedTrip);
                Trips.Remove(SelectedTrip);
                SelectedTrip = null;
            }
            RefreshData();
        }

        [RelayCommand]
        private void EditeTrip()
        {
            _repo.Update(EditedTrip);

            RefreshData();
        }


        private void RefreshData()
        {
            List<TripJavitva> trips = _repo.GetAll().ToList();
            Trips = new ObservableCollection<TripJavitva>(trips);
        }
    }
}
