// Dispara o download de um arquivo gerado no servidor (Blazor Server não tem acesso
// direto ao filesystem do navegador, então isso decodifica um base64 e cria um link
// temporário em memória).
window.downloadFileFromBase64 = (filename, base64Content, mimeType) => {
    const link = document.createElement('a');
    link.href = `data:${mimeType};base64,${base64Content}`;
    link.download = filename;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};

// Anexos protegidos (KYC) chegam do servidor como data URL. Converter para blob: permite
// abrir num <a target="_blank"> — o navegador bloqueia abrir data: numa aba nova, e o
// PDF só aparece no leitor nativo assim.
window.workinFiles = {
    toBlobUrl: async (dataUrl) => URL.createObjectURL(await (await fetch(dataUrl)).blob()),
    revoke: (urls) => urls.forEach(u => URL.revokeObjectURL(u)),
};
