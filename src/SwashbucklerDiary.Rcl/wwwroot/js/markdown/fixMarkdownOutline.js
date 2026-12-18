function fixOutineClick(dotNetCallbackRef, listenElement, previewElement) {
    if (!listenElement || !previewElement) {
        return;
    }

    listenElement.addEventListener('click', (event) => {
        scrollToTargetItem(dotNetCallbackRef, previewElement, event.target);
    });
}

function fixMobileOutlientClick(dotNetCallbackRef, listenElement, previewElement) {
    if (!listenElement || !previewElement) {
        return;
    }

    listenElement.addEventListener('click', async (event) => {
        if (event.target.classList.contains("vditor-outline__action")) {
            return;
        }

        await dotNetCallbackRef.invokeMethodAsync('CloseMobileOutline');
        scrollToTargetItem(dotNetCallbackRef, previewElement, event.target);
    });
}

function scrollToTargetItem(dotNetCallbackRef, previewElement, element) {
    if (element.classList.contains("vditor-outline__action")) return;

    const tocItem = element.closest('[data-target-id]');
    if (!tocItem) return;

    const dataTargetId = tocItem.getAttribute('data-target-id');
    if (!dataTargetId) return;

    scrollToId(dotNetCallbackRef, previewElement, dataTargetId);
}

function scrollToId(dotNetCallbackRef, previewElement, id) {
    if (!previewElement || !id) return;

    let targetId = id;
    try {
        targetId = decodeURIComponent(id);
    } catch {
        /* 保留原始 id */
    }

    const targetElement = previewElement.querySelector('#' + CSS.escape(targetId));
    if (!targetElement) return;

    if (!location.hash || location.hash.slice(1) != id) {
        const targetUrl = new URL(window.location.href);
        targetUrl.hash = '#' + targetId;
        dotNetCallbackRef.invokeMethodAsync('NavigateToReplace', targetUrl.toString());
    }

    requestAnimationFrame(() => {
        targetElement.scrollIntoView({ behavior: "smooth" });
    })
}

export { fixOutineClick, fixMobileOutlientClick, scrollToId }