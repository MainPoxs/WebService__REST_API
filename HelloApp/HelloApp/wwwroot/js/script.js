//Загрузка площадок
async function loadPlatforms() {

    const response = await fetch("/platforms", {
        method: "POST",
        headers: { "Accept": "application/json" }
    });

    if (response.ok === true) {
        const platforms = await response.json();
    }
    else {
        const error = await response.json();
        console.log(error.message);
        alert("Ошибка загрузки!");
    }
}

//Поиск площадок для заданной локации
async function searchPlatforms() {
    const location = document.getElementById('searchQuery').value;

    if (!location) {
        alert('Пожалуйста, введите запрос');
        return;
    }

    try {
        const response = await fetch(`/platforms/${location}`,
            {
                method: "GET",
                headers: { "Accept": "application/json" }
            });

        if (!response.ok) {
            throw new Error("По запросу ничего не найдено!");
        }

        const platforms = await response.json();
        document.getElementById('result').innerHTML = '<pre>' + JSON.stringify(platforms, null, 2) + '</pre>';
    } catch (error) {
        document.getElementById('result').textContent = error.message;
    }
}


loadPlatforms();
