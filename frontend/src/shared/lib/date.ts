/**
 * 端末の今日の日付を `YYYY-MM-DD` で返す。
 *
 * `sv-SE` は、この形式で日付を書く地域設定。
 *
 * @returns 今日の日付
 */
export const localToday = (): string => new Date().toLocaleDateString('sv-SE')
