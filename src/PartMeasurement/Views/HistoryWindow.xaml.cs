using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PartMeasurement.Models;

namespace PartMeasurement.Views
{
    public partial class HistoryWindow : Window
    {
        private readonly List<MeasurementResult> _allHistory;
        private ObservableCollection<MeasurementResult> _filteredHistory;

        public HistoryWindow(List<MeasurementResult> history)
        {
            InitializeComponent();
            _allHistory = history ?? new List<MeasurementResult>();
            _filteredHistory = new ObservableCollection<MeasurementResult>(_allHistory.OrderByDescending(r => r.MeasureTime));

            FromDatePicker.SelectedDate = DateTime.Now.AddDays(-7);
            ToDatePicker.SelectedDate = DateTime.Now;

            RefreshData();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            var fromDate = FromDatePicker.SelectedDate ?? DateTime.MinValue;
            var toDate = ToDatePicker.SelectedDate?.AddDays(1) ?? DateTime.MaxValue;

            var filtered = _allHistory
                .Where(r => r.MeasureTime >= fromDate && r.MeasureTime <= toDate)
                .OrderByDescending(r => r.MeasureTime)
                .ToList();

            _filteredHistory = new ObservableCollection<MeasurementResult>(filtered);
            HistoryDataGrid.ItemsSource = _filteredHistory;
            DetailText.Text = $"共 {filtered.Count} 条记录";
        }

        private void HistoryDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryDataGrid.SelectedItem is MeasurementResult selected)
            {
                var detail = $"测量时间: {selected.MeasureTime:yyyy-MM-dd HH:mm:ss}\n";
                detail += $"方案名称: {selected.SolutionName}\n";
                detail += $"图片名称: {selected.ImageName}\n";
                detail += $"判定结果: {(selected.IsPassed ? "合格 (OK)" : "不合格 (NG)")}\n";
                detail += new string('-', 50) + "\n";
                detail += $"{"测量项",-18} {"测量值",-12} {"标称值",-12} {"偏差",-12} {"判定"}\n";
                detail += new string('-', 70) + "\n";

                foreach (var item in selected.Items)
                {
                    detail += $"{item.Name,-18} {item.Value,10:F4}  {item.NominalValue,10:F4}  {item.Deviation,10:F4}  {item.StatusText}\n";
                }

                DetailText.Text = detail;
            }
        }
    }
}