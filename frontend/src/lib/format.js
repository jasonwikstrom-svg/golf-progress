export const CATEGORY_LABELS = {
    Tee: "Tee",
    Approach: "Approach",
    ShortGame: "Short Game",
    Putting: "Putting",
};

// +0.81 / -0.60 (real minus sign, easier to read)
export function formatSg(value) {
    const text = Math.abs(value).toFixed(2);
    if (value > 0) return `+${text}`;
    if (value < 0) return `-${text}`;
    return text;
}