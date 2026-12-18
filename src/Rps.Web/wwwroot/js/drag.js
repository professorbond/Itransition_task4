document.addEventListener("dragstart", event => {
    const handle = event.target instanceof Element ? event.target.closest("[data-drag-handle]") : null;
    if (!handle || !event.dataTransfer) {
        return;
    }
    event.dataTransfer.effectAllowed = "move";
    event.dataTransfer.setData("text/plain", handle.getAttribute("data-drag-handle") ?? "");
    const row = handle.closest("[data-drag-row]");
    if (row) {
        event.dataTransfer.setDragImage(row, 24, 24);
    }
});
