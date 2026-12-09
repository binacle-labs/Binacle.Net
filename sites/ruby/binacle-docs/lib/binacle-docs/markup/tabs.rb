# frozen_string_literal: true

require 'nokogiri'

module Binacle
  module Docs
    module Markup
      # Code blocks in a row, each named in data-tab, become tabs. The first says what they choose between, in
      # data-tabs.
      module Tabs
        TABS = '<div class="tabs" data-tabs=""><div class="tabs__list" role="tablist"></div></div>'

        private

        def name_tabs(fragment)
          fragment.css('[data-tabs]').each do |first|
            blocks = tab_blocks(first)
            first.replace(tabs(first['data-tabs'], blocks))
            blocks.drop(1).each(&:remove)
          end

          stray = fragment.at_css('[data-tab]')
          raise ArgumentError, "no data-tabs before the tab #{stray['data-tab']}" if stray
        end

        def tab_blocks(first)
          blocks = [first]
          while (following = blocks.last.next_element)&.key?('data-tab') && !following.key?('data-tabs')
            blocks << following
          end
          blocks
        end

        def tabs(label, blocks)
          raise ArgumentError, "a tab with no data-tab, in #{label}" unless blocks.all? { |block| block['data-tab'] }

          box = Nokogiri::HTML5.fragment(TABS).first_element_child
          list = box.first_element_child
          list['aria-label'] = label
          blocks.each_with_index do |block, index|
            add_tab(list, block['data-tab'], index.zero?)
            add_panel(box, block, index.zero?)
          end
          box
        end

        def add_tab(list, name, selected)
          list.add_child('<button type="button" class="tabs__tab" role="tab"></button>')
          list.last_element_child['aria-selected'] = selected.to_s
          list.last_element_child.content = name
        end

        def add_panel(box, block, selected)
          box.add_child(%(<div class="tabs__panel" role="tabpanel"#{' hidden=""' unless selected}></div>))
          copy = block.dup
          copy.remove_attribute('data-tab')
          copy.remove_attribute('data-tabs')
          box.last_element_child.add_child(copy)
        end
      end
    end
  end
end
