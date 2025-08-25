using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskPlanner.Data;
using TaskPlanner.Models;

namespace TaskPlanner.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        
        // Внедряю контекст БД через конструктор (dependency injection)
        public TasksController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        // GET: Tasks
        // Отображение списка всех задач
        public async Task<IActionResult> Index()
        {
            // Получаю все задачи и сортирую по приоритету (сначала важные)
            var tasks = await _context.Tasks
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.IsCompleted)
                .ToListAsync();
                
            return View(tasks);
        }
        
        // GET: Tasks/Details/5
        // Просмотр деталей конкретной задачи
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var taskItem = await _context.Tasks
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (taskItem == null)
            {
                return NotFound();
            }
            
            return View(taskItem);
        }
        
        // GET: Tasks/Create
        // Отображение формы создания новой задачи
        public IActionResult Create()
        {
            return View();
        }
        
        // POST: Tasks/Create
        // Сохранение новой задачи в БД
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,DueDate,Priority")] TaskItem taskItem)
        {
            // Проверяю валидность модели
            if (ModelState.IsValid)
            {
                _context.Add(taskItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            // Если модель невалидна, возвращаю форму с ошибками
            return View(taskItem);
        }
        
        // GET: Tasks/Edit/5
        // Отображение формы редактирования задачи
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem == null)
            {
                return NotFound();
            }
            
            return View(taskItem);
        }
        
        // POST: Tasks/Edit/5
        // Сохранение изменений задачи
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,CreatedDate,DueDate,IsCompleted,Priority")] TaskItem taskItem)
        {
            if (id != taskItem.Id)
            {
                return NotFound();
            }
            
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(taskItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaskItemExists(taskItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            
            return View(taskItem);
        }
        
        // GET: Tasks/Delete/5
        // Подтверждение удаления задачи
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            
            var taskItem = await _context.Tasks
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (taskItem == null)
            {
                return NotFound();
            }
            
            return View(taskItem);
        }
        
        // POST: Tasks/Delete/5
        // Удаление задачи из БД
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem != null)
            {
                _context.Tasks.Remove(taskItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        
        // Проверка существования задачи
        private bool TaskItemExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
        
        // POST: Tasks/ToggleComplete/5
        // Быстрое переключение статуса выполнения задачи
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var taskItem = await _context.Tasks.FindAsync(id);
            if (taskItem != null)
            {
                taskItem.IsCompleted = !taskItem.IsCompleted;
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index));
        }
    }
}
