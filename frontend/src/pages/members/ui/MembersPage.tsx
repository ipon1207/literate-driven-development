import { useMembers } from '@/entities/member'
import { RegisterMemberForm } from '@/features/register-member'
import { QueryView } from '@/shared/ui'

/** 利用者を登録し、一覧するページ。 */
export function MembersPage() {
  return (
    <>
      <h1>利用者</h1>
      <RegisterMemberForm />
      <QueryView query={useMembers()}>
        {(members) => (
          <ul className="rows">
            {members.map((member) => (
              <li key={member.id}>{member.name}</li>
            ))}
          </ul>
        )}
      </QueryView>
    </>
  )
}
