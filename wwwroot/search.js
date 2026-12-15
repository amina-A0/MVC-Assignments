const search = document.querySelector(".search");
const entries = document.querySelectorAll("[data-entry]");
const count = document.getElementById("count");
const label = count.textContent.trim().split(" ")[1];

function filterEntries() {
    const query = search.value.trim().toLowerCase();
    let matches = 0;
    for (const entry of entries) {
        entry.hidden = !entry.textContent.toLowerCase().includes(query);
        if (!entry.hidden) matches++;
    }
    count.textContent = matches + " " + label;
    document.getElementById("empty").hidden = matches !== 0;
}

search.addEventListener("input", filterEntries);
filterEntries();
