// Скрипты для планировщика задач

// Подтверждение удаления через JavaScript (дополнительная защита)
document.addEventListener('DOMContentLoaded', function() {
    // Находим все кнопки удаления
    const deleteButtons = document.querySelectorAll('a[href*="/Delete/"]');
    
    deleteButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            // Спрашиваю подтверждение перед переходом на страницу удаления
            if (!confirm('Вы действительно хотите удалить эту задачу?')) {
                e.preventDefault();
            }
        });
    });

});
