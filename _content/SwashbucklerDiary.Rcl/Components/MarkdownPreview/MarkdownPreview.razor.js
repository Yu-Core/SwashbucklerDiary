import { previewImage } from '../../js/previewMediaElement.js';
import { fixOutineClick, fixMobileOutlientClick } from '../../js/markdown/fixMarkdownOutline.js'
import { renderLinkCards } from '../../js/link-card.js'

function handleCopy(dotNetCallbackRef, element) {
    element.querySelectorAll(".vditor-copy span").forEach(span => {
        span.addEventListener('click', function (event) {
            dotNetCallbackRef.invokeMethodAsync("Copy");
        });
    })
}

function afterMarkdown(dotNetCallbackRef, element, options) {
    if (!element) {
        return;
    }

    handleCopy(dotNetCallbackRef, element);
    previewImage(dotNetCallbackRef, element);

    if (options.autoPlay) {
        handleAutoPlay(element);
    }

    if (options.linkBase) {
        handleLinkBase(element, options.linkBase);
    }

    handleUrlScheme(element, options.schemes);

    renderOutline(dotNetCallbackRef, element, options.outlineElement);
    renderMobileOutline(dotNetCallbackRef, element, options.mobileOutlineElement);

    if (options.linkCard) {
        handleLinkCard(element, options.proxyUrl);
    }
}

function handleAutoPlay(element) {
    if (!element) {
        return;
    }
    const mediaElement = element.querySelector('audio, video');
    if (mediaElement) {
        // play() possible error
        mediaElement.autoplay = true;
    }
}

function handleUrlScheme(element, schemes) {
    if (!element) {
        return;
    }

    const prefixes = schemes.map(scheme => `${scheme}://`);
    const links = element.querySelectorAll('a');

    links.forEach(link => {
        const originalHref = link.getAttribute('href');

        if (!originalHref) {
            return;
        }

        for (let prefix of prefixes) {
            if (originalHref.startsWith(prefix)) {
                const newHref = originalHref.substring(prefix.length);
                link.setAttribute('href', newHref);
                break;
            }
        }
    });
}

function handleLinkBase(element, linkBase) {
    if (!element) {
        return;
    }
    element.querySelectorAll("a").forEach(a => {
        let href = a.href;

        // 删除指定的基础路径
        if (href.startsWith(linkBase)) {
            href = href.substring(linkBase.length);

            if (href.startsWith('/')) {
                href = href.substring(1);
            }

            a.href = href;
        }
    })
}

function renderOutline(dotNetCallbackRef, previewElement, outlineElement) {
    if (!previewElement || !outlineElement) {
        return;
    }

    Vditor.outlineRender(previewElement, outlineElement);
    fixOutineClick(dotNetCallbackRef, outlineElement.firstElementChild, previewElement);
}

function renderMobileOutline(dotNetCallbackRef, previewElement, mobileOutlineElement) {
    if (!previewElement || !mobileOutlineElement) {
        return;
    }

    Vditor.outlineRender(previewElement, mobileOutlineElement);
    fixMobileOutlientClick(dotNetCallbackRef, mobileOutlineElement.firstElementChild, previewElement);
}

function handleLinkCard(element, proxyUrl) {
    if (!element) {
        return;
    }

    const options = {
        proxyUrl: proxyUrl || 'https://api.allorigins.win/raw?url=',
        faviconSrc: "_content/SwashbucklerDiary.Rcl/img/link.svg"
    };

    const links = Array.from(element.querySelectorAll("a[href]"))
        .filter(link => {
            const parent = link.parentElement;
            if (!parent || parent.childNodes.length !== 1) {
                return false;
            }

            const href = link.href;
            return href.startsWith('http') && !href.startsWith(document.baseURI);
        });

    if (links.length === 0) {
        return;
    }

    renderLinkCards(links, options);
}

export { afterMarkdown }
