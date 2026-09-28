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
