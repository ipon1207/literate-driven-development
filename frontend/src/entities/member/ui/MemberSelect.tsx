import type { Member } from '../model/member.ts'

/** {@link MemberSelect} の入力。 */
export interface MemberSelectProps {
  /** 選べる利用者。 */
  members: Member[]
}

/**
 * 誰の操作かを選ぶ欄。選ばれた利用者の識別子を `memberId` として送る。
 *
 * ログインの仕組みがないので、操作のたびに本人を選んでもらう。
 */
export function MemberSelect({ members }: MemberSelectProps) {
  return (
    <select name="memberId" aria-label="利用者" required defaultValue="">
      <option value="" disabled>
        利用者
      </option>
      {members.map((member) => (
        <option key={member.id} value={member.id}>
          {member.name}
        </option>
      ))}
    </select>
  )
}
