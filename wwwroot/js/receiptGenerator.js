window.receiptGenerator = {
    downloadPng: async (elementId, fileName) => {
        const node = document.getElementById(elementId);
        if (!node || typeof htmlToImage === 'undefined') return;

        let dataUrl;
        try {
            dataUrl = await htmlToImage.toPng(node, {
                pixelRatio: 2,
                cacheBust: true
            });
        } catch {
            // fallback if external google fonts stylesheet blocks font inlining
            dataUrl = await htmlToImage.toPng(node, {
                pixelRatio: 2,
                skipFonts: true,
                cacheBust: true
            });
        }

        const link = document.createElement('a');
        link.download = fileName || 'page-and-palette-receipt.png';
        link.href = dataUrl;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    },

    printReceipt: () => {
        window.print();
    }
};