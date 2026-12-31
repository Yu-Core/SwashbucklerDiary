import { fixOutineClick, scrollToId } from '../../js/markdown/fixMarkdownOutline.js'

// Store event listeners to prevent duplicates
const eventListeners = new WeakMap();

function preview(dotNetCallbackRef, previewElement, text, options, optimize) {
    if (!previewElement) {
        return;
    }

    if (!text) {
        previewElement.innerHTML = '';
        return;
    }

    let VditorOptions = {
        ...options,
        after: () => {
            processMediaElements(previewElement);
            if (optimize) {
                handleUrlHash(dotNetCallbackRef, previewElement);
                fixToc(dotNetCallbackRef, previewElement);
                fixAnchorLinkNavigate(dotNetCallbackRef, previewElement);
            }

            dotNetCallbackRef.invokeMethodAsync('After');
        }
    }
    Vditor.preview(previewElement, text, VditorOptions);
}

async function md2htmlPreview(dotNetCallbackRef, previewElement, text, options, patch) {
    if (!previewElement) {
        return;
    }

    if (!text) {
        previewElement.innerHTML = '';
        return;
    }

    let html = await Vditor.md2html(text, options);
    previewElement.innerHTML = html;
    previewElement.classList.add("vditor-reset");
    if (options.theme) {
        Vditor.setContentTheme(options.theme.current, options.theme.path);
    }

    processMediaElements(previewElement);
    if (patch) {
        handleUrlHash(dotNetCallbackRef, previewElement);
        fixToc(dotNetCallbackRef, previewElement);
        fixAnchorLinkNavigate(dotNetCallbackRef, previewElement);
    }

    dotNetCallbackRef.invokeMethodAsync('After');
}

async function renderLazyLoadingImage(element) {
    if (!element) {
        return;
    }

    if (!("IntersectionObserver" in window)) {
        return;
    }

    const imgs = element.querySelectorAll("img[data-src]");
    await Promise.all(Array.from(imgs).map(loadImageImmediately));
}

function loadImageImmediately(img) {
    return new Promise((resolve) => {
        const src = img.getAttribute("data-src");
        if (!src) return resolve();
        img.src = src;
        img.removeAttribute("data-src");
        img.onload = img.onerror = () => resolve();
    });
}

function processMediaElements(previewElement) {
    processVideos(previewElement);
    processIframes(previewElement);
}

//fix Video Not Display First Frame
function processVideos(element) {
    element.querySelectorAll("video").forEach(video => {
        video.playsInline = true;

        if (video.src) {
            const url = new URL(video.src);
            if (!url.hash) {
                video.src = `${video.src}#t=0.1`;
            }
            return;
        }

        video.querySelectorAll('source[src]').forEach(source => {
            const url = new URL(source.src);
            if (!url.hash) {
                source.src = `${source.src}#t=0.1`;
            }
        });
    });
}

//fix Iframe AllowFullscreen
function processIframes(element) {
    element.querySelectorAll("iframe").forEach(iframe => {
        iframe.allowFullscreen = true;
    });
}

function handleUrlHash(dotNetCallbackRef, element) {
    if (!location.hash) return;

    scrollToId(dotNetCallbackRef, element, location.hash.slice(1));
}

function fixToc(dotNetCallbackRef, previewElement) {
    fixOutineClick(dotNetCallbackRef, previewElement, previewElement);
}

function fixAnchorLinkNavigate(dotNetCallbackRef, element) {
    const eventListener = eventListeners.get(element);
    if (eventListener) {
        return;
    }

    const handleAnchorClick = (event) => {
        const anchor = event.target.closest?.("a[href^='#']");
        if (!anchor) return;

        event.preventDefault();

        const hashFragment = anchor.getAttribute('href'); // 含 "#" 的完整片段
        if (!hashFragment || hashFragment === '#') return;

        scrollToId(dotNetCallbackRef, element, hashFragment.slice(1));
    };

    element.addEventListener('click', handleAnchorClick);
    eventListeners.set(element, handleAnchorClick);
}

export { preview, md2htmlPreview, renderLazyLoadingImage }
