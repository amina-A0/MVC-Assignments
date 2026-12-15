const searchBox = document.getElementById("lookup");
const buttons = document.querySelectorAll("[data-filter]");
const rows = document.querySelectorAll("[data-state]");
let selected = "All";

function filterSessions() {
    let visible = 0;
    const term = searchBox.value.trim().toLowerCase();
    for (const row of rows) {
        const matches = selected === "All" || row.dataset.state === selected;
        row.hidden = !matches || !row.querySelector(".slot-text").textContent.toLowerCase().includes(term);
        if (!row.hidden) visible++;
    }
    document.getElementById("empty").hidden = visible !== 0;
}

for (const button of buttons) {
    button.addEventListener("click", () => {
        selected = button.dataset.filter;
        for (const item of buttons) item.setAttribute("aria-pressed", item === button);
        filterSessions();
    });
}
searchBox.addEventListener("input", filterSessions);
