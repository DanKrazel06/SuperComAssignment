export const PAGE_SIZE = 6

export const PHONE_REGEX = /^\+?\d{9,15}$/

export const isValidEmail = (email: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
export const isValidPhone = (phone: string) => PHONE_REGEX.test(phone)
