export function formatDate(tarih: string | Date | null | undefined): string {
    if (!tarih) return "";
    const d = new Date(tarih);
    if (isNaN(d.getTime())) return "";
    return d.toISOString().split("T")[0];
}
