import { useCategories } from '@/entities/category'
import { RegisterCategoryForm } from '@/features/register-category'
import { RegisterEquipmentForm } from '@/features/register-equipment'
import { EquipmentBoard } from '@/widgets/equipment-board'

/** 備品を登録し、借りる、予約する、修理に出すページ。 */
export function EquipmentPage() {
  const categories = useCategories().data ?? []
  return (
    <>
      <h1>備品</h1>
      <RegisterCategoryForm />
      <RegisterEquipmentForm categories={categories} />
      <EquipmentBoard />
    </>
  )
}
