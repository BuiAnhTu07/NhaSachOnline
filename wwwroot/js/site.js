// Khi link ảnh hỏng, vẽ bìa tạm từ tên sách. Không chèn nội dung sách vào mã HTML.
function replaceCover(image) {
    if (!(image instanceof HTMLImageElement) || !image.hasAttribute("data-cover")) return;
    const id = Math.abs(Number(image.dataset.cover) || 0);
    image.removeAttribute("data-cover");
    const title = image.dataset.bookTitle?.trim();
    const canvas = document.createElement("canvas");
    canvas.width = 580;
    canvas.height = 840;
    const ctx = canvas.getContext("2d");
    if (!title || !ctx) {
        image.src = "/images/cover.svg";
        return;
    }

    const palettes = [
        ["#184941", "#ffd492", "#78aa87", "#3f7761"],
        ["#603047", "#ffd69e", "#ea8f76", "#aa5260"],
        ["#243e5b", "#f7dd9e", "#73acb8", "#4e7295"],
        ["#f5d6a4", "#70301f", "#dc885a", "#b85333"],
        ["#dadcbd", "#1b3d2a", "#9ca867", "#47745a"],
        ["#3b3156", "#f3caa8", "#c996ae", "#806689"]
    ];
    const [paper, ink, light, dark] = palettes[id % palettes.length];
    ctx.scale(2, 2);
    ctx.fillStyle = paper;
    ctx.fillRect(0, 0, 290, 420);
    ctx.strokeStyle = ink;
    ctx.strokeRect(24, 14, 252, 392);

    // Mặt trời và các lớp núi ở nửa dưới bìa.
    ctx.save();
    ctx.beginPath();
    ctx.rect(25, 16, 250, 389);
    ctx.clip();
    const sun = 90 + (id * 41) % 119;
    for (const radius of [47, 56, 66]) {
        ctx.fillStyle = ink;
        ctx.beginPath();
        ctx.arc(sun, 291, radius, 0, Math.PI * 2);
        if (radius === 47) ctx.fill();
        else ctx.stroke();
    }
    [light, dark, paper].forEach((color, index) => {
        const y = 298 + index * 35;
        const delta = (id % 2 === index % 2 ? -1 : 1) * 59;
        ctx.fillStyle = color;
        ctx.beginPath();
        ctx.moveTo(0, y);
        ctx.bezierCurveTo(90, y + delta, 175, y - delta, 290, y + delta / 6);
        ctx.lineTo(290, 420);
        ctx.lineTo(0, 420);
        ctx.fill();
    });
    ctx.restore();

    ctx.textAlign = "center";
    ctx.fillStyle = ink;
    ctx.font = "bold 11px Arial, sans-serif";
    ctx.fillText("N H À   S Á C H   O N L I N E", 150, 48);
    ctx.fillText("◆", 150, 388);
    const fontSize = title.length <= 20 ? 30 : title.length <= 39 ? 26 : 22;
    ctx.font = "bold " + fontSize + "px Times New Roman, serif";
    const lines = [];
    for (const word of title.split(/\s+/)) {
        const last = lines.length - 1;
        if (last < 0 || ctx.measureText(lines[last] + " " + word).width > 221) lines.push(word);
        else lines[last] += " " + word;
    }
    if (lines.length > 5) lines[4] += "…";
    const lineHeight = fontSize * 1.25;
    const first = 144 - (Math.min(5, lines.length) - 1) * lineHeight / 2;
    lines.slice(0, 5).forEach((line, i) => ctx.fillText(line, 150, first + i * lineHeight, 221));

    const spine = ctx.createLinearGradient(0, 0, 20, 0);
    spine.addColorStop(0, "#0003");
    spine.addColorStop(.28, "#fff2");
    spine.addColorStop(.55, "#0003");
    spine.addColorStop(1, "#0000");
    ctx.fillStyle = spine;
    ctx.fillRect(0, 0, 21, 420);
    image.src = canvas.toDataURL("image/png");
}

document.addEventListener("error", event => replaceCover(event.target), true);
document.querySelectorAll("img[data-cover]").forEach(image => {
    if (image.getAttribute("src") === "/images/cover.svg" || (image.complete && !image.naturalWidth)) {
        replaceCover(image);
    }
});

document.querySelectorAll("form[data-confirm]").forEach(form => {
    form.addEventListener("submit", event => {
        if (!window.confirm(form.dataset.confirm)) event.preventDefault();
    });
});

// Gợi ý chỉ chuyển khi người đọc chọn. Không tự động lật sách đang xem.
const controls = document.querySelector(".slide-nav");
if (controls) {
    const books = document.querySelectorAll(".spotlight .pick");
    const tabs = controls.querySelectorAll("button");
    controls.hidden = false;
    tabs.forEach((tab, i) => {
        tab.addEventListener("click", () => {
            tabs.forEach((item, index) => {
                item.setAttribute("aria-pressed", String(index === i));
                books[index].hidden = i !== index;
            });
        });
    });
}
