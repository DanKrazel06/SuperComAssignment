import ReactSelect from 'react-select/creatable'
import type { MultiValue, ActionMeta } from 'react-select'
import { useGetTagsQuery, useCreateTagMutation } from '../store/api'
import type { Tag } from '../types'

interface Option {
  value: number
  label: string
}

interface Props {
  value: number[]
  onChange: (ids: number[]) => void
}

export default function TagSelect({ value, onChange }: Props) {
  const { data: tags = [] } = useGetTagsQuery()
  const [createTag] = useCreateTagMutation()

  const options: Option[] = tags.map((t: Tag) => ({ value: t.id, label: t.name }))
  const selected: Option[] = options.filter((o) => (value ?? []).includes(o.value))

  const handleChange = async (
    newValue: MultiValue<Option>,
    actionMeta: ActionMeta<Option>
  ) => {
    if (actionMeta.action === 'create-option' && actionMeta.option) {
      const created = await createTag({ name: actionMeta.option.label }).unwrap()
      onChange([...value, created.id])
    } else {
      onChange(newValue.map((o) => o.value))
    }
  }

  return (
    <ReactSelect
      isMulti
      options={options}
      value={selected}
      onChange={handleChange}
      placeholder="Type to search or create a tag…"
      classNamePrefix="react-select"
      formatCreateLabel={(inputValue) => `+ Create tag "${inputValue}"`}
      noOptionsMessage={() => 'Type a name to create a new tag'}
      menuPortalTarget={document.body}
      styles={{ menuPortal: (base) => ({ ...base, zIndex: 9999 }) }}
    />
  )
}
