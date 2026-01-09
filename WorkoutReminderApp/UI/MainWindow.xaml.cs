using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WorkoutReminderApp.Data;
using WorkoutReminderApp.Models;
using WorkoutReminderApp.Services;


namespace WorkoutReminderApp
{
    public partial class MainWindow : Window
    {
        private readonly TimeService _timeService;
        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();

            _timeService = new TimeService();
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            _timer.Tick += async (s, e) => await UpdateTimeAsync();
            _timer.Start();

            Loaded += async (s, e) =>
            {
                await UpdateTimeAsync();
                LoadWorkoutsFromDatabase();
                LoadWeightsFromDatabase();
                LoadActivitiesFromDatabase();
                LoadRemindersFromDatabase(); // Загрузка напоминаний
            };
        }

        private async Task UpdateTimeAsync()
        {
            try
            {
                var currentTime = await _timeService.GetCurrentTimeAsync("Europe/Moscow");
                TimeTextBlock.Text = currentTime.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                TimeTextBlock.Text = "Ошибка получения времени";
            }
        }


        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AddWorkout_Click(object sender, RoutedEventArgs e)
        {
            string workoutType = (WorkoutTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указан";
            string duration = WorkoutDurationTextBox.Text;
            if (TimeSpan.TryParseExact(duration, @"h\:mm", null, out TimeSpan workoutDuration))
            {
                string workoutInfo = $"{WorkoutDatePicker.SelectedDate?.ToShortDateString()} - {workoutType}, {workoutDuration}";
                WorkoutListBox.Items.Add(workoutInfo);

                // Сохранение в базу данных
                SaveWorkoutToDatabase(workoutType, workoutDuration, WorkoutDatePicker.SelectedDate ?? DateTime.Now);
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное время в формате чч:мм.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddWeight_Click(object sender, RoutedEventArgs e)
        {
            string weightInfo = $"{WeightDatePicker.SelectedDate?.ToShortDateString()} - {WeightTextBox.Text} кг";
            WeightListBox.Items.Add(weightInfo);

            // Сохранение записи веса в базу данных
            SaveWeightToDatabase(WeightTextBox.Text, WeightDatePicker.SelectedDate ?? DateTime.Now);
        }

        private void AddActivity_Click(object sender, RoutedEventArgs e)
        {
            string activityType = (ActivityTypeComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указана";
            string duration = ActivityDurationTextBox.Text;
            if (TimeSpan.TryParseExact(duration, @"h\:mm", null, out TimeSpan activityDuration))
            {
                string activityInfo = $"{ActivityDatePicker.SelectedDate?.ToShortDateString()} - {activityType}, {activityDuration}";
                ActivityListBox.Items.Add(activityInfo);

                // Сохранение записи активности в базу данных
                SaveActivityToDatabase(activityType, activityDuration, ActivityDatePicker.SelectedDate ?? DateTime.Now);
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите корректное время в формате чч:мм.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddReminder_Click(object sender, RoutedEventArgs e)
        {
            string reminderText = ReminderTextBox.Text;
            DateTime reminderDate = ReminderDatePicker.SelectedDate ?? DateTime.Now;

            if (!string.IsNullOrEmpty(reminderText))
            {
                string reminderInfo = $"{reminderDate.ToShortDateString()} - {reminderText}";
                ReminderListBox.Items.Add(reminderInfo);

                // Сохранение напоминания в базу данных
                SaveReminderToDatabase(reminderText, reminderDate);
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите текст напоминания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteWorkout_Click(object sender, RoutedEventArgs e)
        {
            if (WorkoutListBox.SelectedItem != null)
            {
                string selectedWorkout = WorkoutListBox.SelectedItem.ToString();
                if (MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new ApplicationDbContext())
                        {
                            var parts = selectedWorkout.Split('-');
                            DateTime date = DateTime.Parse(parts[0].Trim());
                            string type = parts[1].Split(',')[0].Trim();

                            var workout = context.Workouts.FirstOrDefault(w => w.Date == date && w.Type == type);
                            if (workout != null)
                            {
                                context.Workouts.Remove(workout);
                                context.SaveChanges();
                                LoadWorkoutsFromDatabase(); // Обновляем список тренировок
                            }
                            else
                            {
                                MessageBox.Show("Тренировка не найдена в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        MessageBox.Show("Тренировка успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении тренировки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите тренировку для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteWeight_Click(object sender, RoutedEventArgs e)
        {
            if (WeightListBox.SelectedItem != null)
            {
                string selectedWeight = WeightListBox.SelectedItem.ToString();
                if (MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new ApplicationDbContext())
                        {
                            var parts = selectedWeight.Split('-');
                            DateTime date = DateTime.Parse(parts[0].Trim());
                            decimal weightValue = decimal.Parse(parts[1].Replace("кг", "").Trim());

                            var weight = context.Weights.FirstOrDefault(w => w.Date == date && w.Value == weightValue);
                            if (weight != null)
                            {
                                context.Weights.Remove(weight);
                                context.SaveChanges();
                                LoadWeightsFromDatabase(); // Обновляем список веса
                            }
                            else
                            {
                                MessageBox.Show("Запись веса не найдена в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        MessageBox.Show("Запись веса успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении записи веса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись веса для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteActivity_Click(object sender, RoutedEventArgs e)
        {
            if (ActivityListBox.SelectedItem != null)
            {
                string selectedActivity = ActivityListBox.SelectedItem.ToString();
                if (MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new ApplicationDbContext())
                        {
                            var parts = selectedActivity.Split('-');
                            DateTime date = DateTime.Parse(parts[0].Trim());
                            string type = parts[1].Split(',')[0].Trim();

                            var activity = context.Activities.FirstOrDefault(a => a.Date == date && a.Type == type);
                            if (activity != null)
                            {
                                context.Activities.Remove(activity);
                                context.SaveChanges();
                                LoadActivitiesFromDatabase(); // Обновляем список активности
                            }
                            else
                            {
                                MessageBox.Show("Запись активности не найдена в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        MessageBox.Show("Запись активности успешно удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении записи активности: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись активности для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteReminder_Click(object sender, RoutedEventArgs e)
        {
            if (ReminderListBox.SelectedItem != null)
            {
                string selectedReminder = ReminderListBox.SelectedItem.ToString();

                var result = MessageBox.Show(
                    "Вы уверены, что хотите удалить это напоминание?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Разбор строки напоминания
                        var parts = selectedReminder.Split('-');
                        if (parts.Length < 2)
                        {
                            MessageBox.Show("Невозможно разобрать выбранное напоминание. Проверьте формат строки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        if (!DateTime.TryParse(parts[0].Trim(), out DateTime date))
                        {
                            MessageBox.Show("Неверный формат даты в выбранном напоминании.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        string title = parts[1].Trim();

                        using (var context = new ApplicationDbContext())
                        {
                            // Поиск и удаление напоминаний с заданной датой и названием
                            var reminders = context.Reminders
                                                   .Where(r => r.ReminderDateTime == date && r.Title == title)
                                                   .ToList();

                            if (reminders.Any())
                            {
                                context.Reminders.RemoveRange(reminders);
                                await context.SaveChangesAsync(); // Асинхронное сохранение
                                MessageBox.Show("Напоминание успешно удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                MessageBox.Show("Напоминание не найдено в базе данных.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }

                        // Удаление напоминания из интерфейса
                        ReminderListBox.Items.Remove(ReminderListBox.SelectedItem);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении напоминания: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите напоминание для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private void LoadWorkoutsFromDatabase()
        {
            WorkoutListBox.Items.Clear();
            using (var context = new ApplicationDbContext())
            {
                var workouts = context.Workouts.ToList();
                foreach (var workout in workouts)
                {
                    string workoutInfo = $"{workout.Date.ToShortDateString()} - {workout.Type}, {workout.Duration}";
                    WorkoutListBox.Items.Add(workoutInfo);
                }
            }
        }

        private void LoadWeightsFromDatabase()
        {
            WeightListBox.Items.Clear();
            using (var context = new ApplicationDbContext())
            {
                var weights = context.Weights.ToList();
                foreach (var weight in weights)
                {
                    string weightInfo = $"{weight.Date.ToShortDateString()} - {weight.Value} кг";
                    WeightListBox.Items.Add(weightInfo);
                }
            }
        }

        private void LoadActivitiesFromDatabase()
        {
            ActivityListBox.Items.Clear();
            using (var context = new ApplicationDbContext())
            {
                var activities = context.Activities.ToList();
                foreach (var activity in activities)
                {
                    string activityInfo = $"{activity.Date.ToShortDateString()} - {activity.Type}, {activity.Duration}";
                    ActivityListBox.Items.Add(activityInfo);
                }
            }
        }

        private void LoadRemindersFromDatabase()
        {
            // Очистка всех элементов в ListBox
            ReminderListBox.Items.Clear();

            using (var context = new ApplicationDbContext())
            {
                // Загрузка актуальных данных из базы данных
                var reminders = context.Reminders.ToList();

                // Добавление новых данных в ListBox
                foreach (var reminder in reminders)
                {
                    string reminderInfo = $"{reminder.ReminderDateTime.ToShortDateString()} - {reminder.Title}";
                    ReminderListBox.Items.Add(reminderInfo);
                }
            }
        }

        private void SaveWorkoutToDatabase(string type, TimeSpan duration, DateTime date)
        {
            using (var context = new ApplicationDbContext())
            {
                var workout = new Workout
                {
                    Type = type,
                    Duration = duration,
                    Date = date
                };
                context.Workouts.Add(workout);
                context.SaveChanges();
            }
        }

        private void SaveWeightToDatabase(string value, DateTime date)
        {
            using (var context = new ApplicationDbContext())
            {
                var weight = new Weight
                {
                    Value = decimal.Parse(value),
                    Date = date
                };
                context.Weights.Add(weight);
                context.SaveChanges();
            }
        }

        private void SaveActivityToDatabase(string type, TimeSpan duration, DateTime date)
        {
            using (var context = new ApplicationDbContext())
            {
                var activity = new Activity
                {
                    Type = type,
                    Duration = duration,
                    Date = date
                };
                context.Activities.Add(activity);
                context.SaveChanges();
            }
        }

        private void SaveReminderToDatabase(string title, DateTime reminderDate)
        {
            using (var context = new ApplicationDbContext())
            {
                var reminder = new Reminder
                {
                    Title = title,
                    ReminderDateTime = reminderDate
                };
                context.Reminders.Add(reminder);
                context.SaveChanges();
            }
        }
    }
}



