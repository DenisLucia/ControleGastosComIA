import { describe, it, expect, beforeEach } from 'vitest'
import { mount } from '@vue/test-utils'
import ExpenseFormModal from '../ExpenseFormModal.vue'

describe('ExpenseFormModal', () => {
  let wrapper

  beforeEach(() => {
    wrapper = mount(ExpenseFormModal, {
      props: {
        visible: true
      },
      data() {
        return {
          categories: [
            { id: 1, name: 'Food' },
            { id: 2, name: 'Transport' }
          ]
        }
      }
    })
  })

  it('renders properly with categories', () => {
    expect(wrapper.find('select').exists()).toBe(true)
    const options = wrapper.findAll('option')
    expect(options.length).toBe(3) // Including default option
    expect(options[1].text()).toBe('Food')
    expect(options[2].text()).toBe('Transport')
  })

  it('validates required fields', async () => {
    const form = wrapper.find('form')
    await form.trigger('submit')
    
    expect(wrapper.find('.errors').exists()).toBe(true)
  })

  it('emits save event with valid data', async () => {
    // First input without type is the description
    const inputs = wrapper.findAll('input')
    const description = inputs[0]
    const date = wrapper.find('input[type="date"]')
    const amount = wrapper.find('input[type="number"]')
    const category = wrapper.find('select')
    
    await description.setValue('Test expense')
    await amount.setValue(100)
    await date.setValue('2025-11-09')
    await category.setValue(1)
    
    const form = wrapper.find('form')
    await form.trigger('submit')
    
    expect(wrapper.emitted('save')).toBeTruthy()
    const emittedData = wrapper.emitted('save')[0][0]
    expect(emittedData.description).toBe('Test expense')
    expect(emittedData.amount).toBe(100)
    expect(emittedData.categoryId).toBe(1)
  })
})