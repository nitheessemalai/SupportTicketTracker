const table = document.getElementById("ticketTable");
const searchInput = document.getElementById("search");
const statusFilter = document.getElementById("statusFilter");

const loading = document.getElementById("loading");
const empty = document.getElementById("empty");
const error = document.getElementById("error");

let debounceTimer;
let currentRequest;

async function loadTickets() {

    if (currentRequest) {
        currentRequest.abort();
    }

    currentRequest = new AbortController();

    loading.hidden = false;
    empty.hidden = true;
    error.hidden = true;
    table.replaceChildren();

    const params = new URLSearchParams();

    const search = searchInput.value.trim();
    const status = statusFilter.value;

    if (search) params.append("search", search);
    if (status) params.append("status", status);

    try {

        const response = await fetch(
            `/api/tickets?${params.toString()}`,
            { signal: currentRequest.signal }
        );

        if (!response.ok) {
            throw new Error("Unable to load tickets.");
        }

        const tickets = await response.json();

        if (tickets.length === 0) {
            empty.hidden = false;
            return;
        }

        tickets.forEach(ticket => {

            const row = document.createElement("tr");

            const titleCell = document.createElement("td");
            const titleLink = document.createElement("a");

            titleLink.href = `/Tickets/Details/${ticket.id}`;
            titleLink.textContent = ticket.title;

            titleCell.appendChild(titleLink);

            const priorityCell = document.createElement("td");
            const badge = document.createElement("span");

            badge.className =
                `badge priority-${ticket.priority.toLowerCase()}`;

            badge.textContent = ticket.priority;

            priorityCell.appendChild(badge);

            const statusCell = document.createElement("td");
            const select = document.createElement("select");

            select.className = "form-select status-control";

            const statuses = [
                { value: "Open", text: "Open" },
                { value: "InProgress", text: "In Progress" },
                { value: "Closed", text: "Closed" }
            ];

            statuses.forEach(item => {

                const option = document.createElement("option");

                option.value = item.value;
                option.textContent = item.text;

                select.appendChild(option);
            });

            select.value = ticket.status;
            select.dataset.previous = ticket.status;
            select.disabled = ticket.status === "Closed";

            select.addEventListener("change", async function () {
                await updateStatus(ticket.id, select);
            });

            statusCell.appendChild(select);

            const dateCell = document.createElement("td");

            dateCell.textContent =
                new Date(ticket.createdDate).toLocaleDateString();

            const actionCell = document.createElement("td");
            const detailsLink = document.createElement("a");

            detailsLink.href = `/Tickets/Details/${ticket.id}`;
            detailsLink.textContent = "Details";

            actionCell.appendChild(detailsLink);

            row.append(
                titleCell,
                priorityCell,
                statusCell,
                dateCell,
                actionCell
            );

            table.appendChild(row);
        });

    }
    catch (err) {

        if (err.name !== "AbortError") {
            error.textContent = err.message;
            error.hidden = false;
        }

    }
    finally {

        if (!currentRequest.signal.aborted) {
            loading.hidden = true;
        }
    }
}

async function updateStatus(id, select) {

    const previousStatus = select.dataset.previous;
    const newStatus = select.value;

    select.disabled = true;
    error.hidden = true;

    try {

        const response = await fetch(
            `/api/tickets/${id}/status`,
            {
                method: "PATCH",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    status: newStatus
                })
            }
        );

        if (!response.ok) {

            const result = await response.json();

            throw new Error(
                result.message || "Unable to update status."
            );
        }

        select.dataset.previous = newStatus;
        select.disabled = newStatus === "Closed";

    }
    catch (err) {

        select.value = previousStatus;

        error.textContent = err.message;
        error.hidden = false;

        select.disabled = false;
    }
}

searchInput.addEventListener("input", function () {

    clearTimeout(debounceTimer);

    debounceTimer = setTimeout(() => {
        loadTickets();
    }, 400);

});

statusFilter.addEventListener("change", loadTickets);

loadTickets();