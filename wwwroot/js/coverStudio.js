window.coverStudio = (() => {
    let canvas, ctx;
    let paintCanvas, paintCtx;
    let coverImg = null;
    let coverIsFullCanvas = false;
    let stickers = [];
    let selectedStickerId = null;

    let tool = 'brush'; // 'brush' | 'eraser' | 'move'
    let brushColor = '#78350f';
    let brushSize = 6;

    let isPointerDown = false;
    let lastPos = null;
    let dragOffset = { x: 0, y: 0 };
    let paintHistory = [];
    let hasModified = false;

    const BORDER = 22;

    function init(canvasId, existingCoverUrl) {
        canvas = document.getElementById(canvasId);
        if (!canvas) return;
        ctx = canvas.getContext('2d');

        paintCanvas = document.createElement('canvas');
        paintCanvas.width = canvas.width;
        paintCanvas.height = canvas.height;
        paintCtx = paintCanvas.getContext('2d');

        coverImg = null;
        coverIsFullCanvas = false;
        stickers = [];
        selectedStickerId = null;
        paintHistory = [];
        hasModified = false;
        tool = 'brush';

        if (existingCoverUrl) {
            loadImage(existingCoverUrl).then(img => {
                coverImg = img;
                coverIsFullCanvas = true;
                render(false);
            });
        } else {
            render(false);
        }

        canvas.onpointerdown = onPointerDown;
        canvas.onpointermove = onPointerMove;
        canvas.onpointerup = onPointerUp;
        canvas.onpointercancel = onPointerUp;
    }

    function loadImage(src) {
        return new Promise((resolve, reject) => {
            const img = new Image();
            img.onload = () => resolve(img);
            img.onerror = reject;
            img.src = src;
        });
    }

    function getPos(e) {
        const rect = canvas.getBoundingClientRect();
        return {
            x: (e.clientX - rect.left) * (canvas.width / rect.width),
            y: (e.clientY - rect.top) * (canvas.height / rect.height)
        };
    }

    function savePaintSnapshot() {
        if (paintHistory.length >= 20) paintHistory.shift();
        paintHistory.push(paintCtx.getImageData(0, 0, paintCanvas.width, paintCanvas.height));
    }

    function hitTestSticker(x, y) {
        for (let i = stickers.length - 1; i >= 0; i--) {
            const s = stickers[i];
            const half = s.size / 2;
            if (x >= s.x - half && x <= s.x + half && y >= s.y - half && y <= s.y + half) {
                return s;
            }
        }
        return null;
    }

    function onPointerDown(e) {
        e.preventDefault();
        canvas.setPointerCapture(e.pointerId);
        const pos = getPos(e);
        isPointerDown = true;
        lastPos = pos;

        if (tool === 'move') {
            const hit = hitTestSticker(pos.x, pos.y);
            if (hit) {
                selectedStickerId = hit.id;
                dragOffset = { x: pos.x - hit.x, y: pos.y - hit.y };
            } else {
                selectedStickerId = null;
            }
            render(false);
            return;
        }

        // brush or eraser stroke
        savePaintSnapshot();
        hasModified = true;
        drawStroke(pos, pos);
        render(false);
    }

    function onPointerMove(e) {
        if (!isPointerDown) return;
        const pos = getPos(e);

        if (tool === 'move') {
            const s = stickers.find(st => st.id === selectedStickerId);
            if (s) {
                s.x = pos.x - dragOffset.x;
                s.y = pos.y - dragOffset.y;
                hasModified = true;
                render(false);
            }
            return;
        }

        drawStroke(lastPos, pos);
        lastPos = pos;
        render(false);
    }

    function onPointerUp(e) {
        isPointerDown = false;
        lastPos = null;
    }

    function drawStroke(from, to) {
        paintCtx.save();
        paintCtx.lineCap = 'round';
        paintCtx.lineJoin = 'round';
        paintCtx.lineWidth = brushSize;

        if (tool === 'eraser') {
            paintCtx.globalCompositeOperation = 'destination-out';
            paintCtx.strokeStyle = 'rgba(0,0,0,1)';
        } else {
            paintCtx.globalCompositeOperation = 'source-over';
            paintCtx.strokeStyle = brushColor;
        }

        paintCtx.beginPath();
        paintCtx.moveTo(from.x, from.y);
        paintCtx.lineTo(to.x, to.y);
        paintCtx.stroke();
        paintCtx.restore();
    }

    function render(forExport) {
        if (!ctx) return;
        const w = canvas.width;
        const h = canvas.height;

        // 1. white border & canvas base
        ctx.fillStyle = '#ffffff';
        ctx.fillRect(0, 0, w, h);

        // 2. inner cover image or blank canvas guide
        const innerX = BORDER;
        const innerY = BORDER;
        const innerW = w - BORDER * 2;
        const innerH = h - BORDER * 2;

        if (coverImg) {
            if (coverIsFullCanvas) {
                ctx.drawImage(coverImg, 0, 0, w, h);
            } else {
                // draw uploaded cover centered & cropped inside the white border
                ctx.save();
                ctx.beginPath();
                ctx.rect(innerX, innerY, innerW, innerH);
                ctx.clip();

                const imgRatio = coverImg.width / coverImg.height;
                const boxRatio = innerW / innerH;
                let dw, dh, dx, dy;

                if (imgRatio > boxRatio) {
                    dh = innerH;
                    dw = dh * imgRatio;
                    dx = innerX - (dw - innerW) / 2;
                    dy = innerY;
                } else {
                    dw = innerW;
                    dh = dw / imgRatio;
                    dx = innerX;
                    dy = innerY - (dh - innerH) / 2;
                }
                ctx.drawImage(coverImg, dx, dy, dw, dh);
                ctx.restore();
            }
        } else {
            // blank inner canvas look
            ctx.fillStyle = '#faf7f2';
            ctx.fillRect(innerX, innerY, innerW, innerH);

            if (!forExport) {
                ctx.save();
                ctx.strokeStyle = '#d6cbb9';
                ctx.setLineDash([5, 4]);
                ctx.strokeRect(innerX, innerY, innerW, innerH);
                ctx.fillStyle = '#a89a8e';
                ctx.font = '13px sans-serif';
                ctx.textAlign = 'center';
                ctx.fillText('Blank Cover Canvas', w / 2, h / 2 - 6);
                ctx.font = '11px sans-serif';
                ctx.fillText('Paint border or upload cover', w / 2, h / 2 + 14);
                ctx.restore();
            }
        }

        // 3. hand-painted strokes (covers both border & cover)
        ctx.drawImage(paintCanvas, 0, 0);

        // 4. stickers / stamps
        for (const s of stickers) {
            const half = s.size / 2;
            ctx.drawImage(s.img, s.x - half, s.y - half, s.size, s.size);

            if (!forExport && s.id === selectedStickerId) {
                ctx.save();
                ctx.strokeStyle = '#b45309';
                ctx.lineWidth = 1.5;
                ctx.setLineDash([4, 3]);
                ctx.strokeRect(s.x - half - 3, s.y - half - 3, s.size + 6, s.size + 6);
                ctx.restore();
            }
        }
    }

    return {
        init,
        setTool: (t) => { tool = t; render(false); },
        setColor: (c) => { brushColor = c; },
        setBrushSize: (s) => { brushSize = Number(s); },
        setCoverImage: async (dataUrl) => {
            coverImg = await loadImage(dataUrl);
            coverIsFullCanvas = false;
            hasModified = true;
            render(false);
        },
        clearCover: () => {
            coverImg = null;
            coverIsFullCanvas = false;
            hasModified = true;
            render(false);
        },
        undoPaint: () => {
            if (paintHistory.length > 0) {
                const prev = paintHistory.pop();
                paintCtx.putImageData(prev, 0, 0);
                render(false);
            }
        },
        clearPaint: () => {
            savePaintSnapshot();
            paintCtx.clearRect(0, 0, paintCanvas.width, paintCanvas.height);
            hasModified = true;
            render(false);
        },
        addSticker: async (url) => {
            const img = await loadImage(url);
            const id = crypto.randomUUID ? crypto.randomUUID() : String(Date.now());
            stickers.push({
                id,
                img,
                x: canvas.width / 2,
                y: canvas.height / 2,
                size: 64
            });
            selectedStickerId = id;
            tool = 'move';
            hasModified = true;
            render(false);
        },
        setSelectedStickerSize: (size) => {
            const s = stickers.find(st => st.id === selectedStickerId);
            if (s) {
                s.size = Number(size);
                hasModified = true;
                render(false);
            }
        },
        deleteSelectedSticker: () => {
            if (!selectedStickerId) return;
            stickers = stickers.filter(s => s.id !== selectedStickerId);
            selectedStickerId = null;
            hasModified = true;
            render(false);
        },
        exportImageIfModified: () => {
            if (!hasModified) return null;
            render(true);
            const dataUrl = canvas.toDataURL('image/png');
            render(false);
            return dataUrl;
        }
    };
})();