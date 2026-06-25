using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace TextEditor
{
    public partial class MainWindow : Window
    {
        private LinkedList<string> _deque = new LinkedList<string>();
        private List<string> _commandHistory = new List<string>();

        private readonly string[] _availableCommands = new[]
        {
            "prepend <слово> - добавить слово в начало",
            "append <слово> - добавить слово в конец",
            "remove_first - удалить первое слово",
            "remove_last - удалить последнее слово",
            "clear - очистить весь текст",
            "help - показать список команд"
        };

        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplay();
            AddToHistory("Текстовый редактор запущен");
            AddToHistory("Введите 'help' для списка команд");
        }

        private void CommandTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                string command = CommandTextBox.Text.Trim();
                ProcessCommand(command);
                CommandTextBox.Clear();
                e.Handled = true;
            }
        }

        private void ProcessCommand(string commandInput)
        {
            if (string.IsNullOrWhiteSpace(commandInput))
            {
                AddToHistory("> (пустая команда)");
                return;
            }

            AddToHistory($"> {commandInput}");

            string[] parts = commandInput.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                AddToHistory("Ошибка: некорректная команда");
                return;
            }

            string command = parts[0].ToLower();

            try
            {
                switch (command)
                {
                    case "prepend":
                        if (parts.Length < 2)
                            throw new Exception("Укажите слово для добавления в начало");

                        string prependWord = string.Join(" ", parts.Skip(1));
                        _deque.AddFirst(prependWord);
                        AddToHistory($"Слово '{prependWord}' добавлено в начало");
                        break;

                    case "append":
                        if (parts.Length < 2)
                            throw new Exception("Укажите слово для добавления в конец");

                        string appendWord = string.Join(" ", parts.Skip(1));
                        _deque.AddLast(appendWord);
                        AddToHistory($"Слово '{appendWord}' добавлено в конец");
                        break;

                    case "remove_first":
                        if (_deque.Count == 0)
                            throw new Exception("Текст пуст - нечего удалять");

                        string removedFirst = _deque.First.Value;
                        _deque.RemoveFirst();
                        AddToHistory($"Удалено первое слово: '{removedFirst}'");
                        break;

                    case "remove_last":
                        if (_deque.Count == 0)
                            throw new Exception("Текст пуст - нечего удалять");

                        string removedLast = _deque.Last.Value;
                        _deque.RemoveLast();
                        AddToHistory($"Удалено последнее слово: '{removedLast}'");
                        break;

                    case "clear":
                        _deque.Clear();
                        AddToHistory("Текст полностью очищен");
                        break;

                    case "help":
                        AddToHistory("Доступные команды");
                        foreach (var cmd in _availableCommands)
                        {
                            AddToHistory($"  {cmd}");
                        }
                        break;

                    default:
                        throw new Exception($"Неизвестная команда '{command}'. Введите 'help' для списка команд");
                }
            }
            catch (Exception ex)
            {
                AddToHistory($"Ошибка: {ex.Message}");
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            CurrentTextBlock.Text = _deque.Count > 0
                ? string.Join(" ", _deque)
                : "[текст пуст]";

            WordsListBox.ItemsSource = null;
            WordsListBox.ItemsSource = _deque.ToList();

            if (_deque.Count == 0)
            {
                CurrentTextBlock.Background = System.Windows.Media.Brushes.LightGray;
            }
            else
            {
                CurrentTextBlock.Background = System.Windows.Media.Brushes.LightGreen;
            }
        }

        private void AddToHistory(string message)
        {
            _commandHistory.Add($"{DateTime.Now:HH:mm:ss} {message}");

            HistoryListBox.ItemsSource = null;
            HistoryListBox.ItemsSource = _commandHistory;

            if (_commandHistory.Count > 0)
            {
                HistoryListBox.ScrollIntoView(_commandHistory[_commandHistory.Count - 1]);
            }
        }
    }
}